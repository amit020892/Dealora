using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Dealora.Api.Data;
using Dealora.Api.Endpoints;
using Dealora.Api.Models;
using Dealora.Api.Services;
using Dealora.Api.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var databaseProvider = builder.Configuration["Database:Provider"] ?? "Sqlite";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");

builder.Services.AddDbContext<DealoraDbContext>(options =>
{
    if (databaseProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(connectionString);
    else if (databaseProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        options.UseSqlServer(connectionString);
    else
        throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'. Use Sqlite or SqlServer.");
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var demoKey = builder.Configuration["Authentication:DemoSigningKey"];
        if (builder.Environment.IsDevelopment() && !string.IsNullOrWhiteSpace(demoKey))
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(demoKey)),
                RoleClaimType = ClaimTypes.Role,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        }
        else
        {
            options.Authority = builder.Configuration["Authentication:Authority"];
            options.Audience = builder.Configuration["Authentication:Audience"];
            options.RequireHttpsMetadata = true;
        }
    });
builder.Services.AddAuthentication().AddJwtBearer("VendorBearer", options =>
{
    var signingKey = builder.Configuration["Authentication:VendorSigningKey"];
    if (string.IsNullOrWhiteSpace(signingKey) && builder.Environment.IsDevelopment())
        signingKey = builder.Configuration["Authentication:DemoSigningKey"];
    if (string.IsNullOrWhiteSpace(signingKey) || Encoding.UTF8.GetByteCount(signingKey) < 32)
        throw new InvalidOperationException("Configure Authentication:VendorSigningKey with at least 32 bytes.");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = "Dealora.Vendor",
        ValidateAudience = true, ValidAudience = "Dealora.VendorPortal",
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});
builder.Services.AddAuthorization(options =>
{
    // Secure new endpoints by default. Only explicitly reviewed public routes use AllowAnonymous().
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("AdminOnly", policy => policy.RequireAuthenticatedUser().RequireRole("Admin"));
    options.AddPolicy("VendorOnly", policy => policy.AddAuthenticationSchemes("VendorBearer").RequireAuthenticatedUser().RequireRole("Vendor"));
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});
builder.Services.AddScoped<IDealoraEmailSender, SmtpDealoraEmailSender>();
builder.Services.AddSingleton<VendorApplicationBatchProcessor>();
var vendorProcessingMode = builder.Configuration["VendorProcessing:Mode"] ?? "Api";
if (vendorProcessingMode.Equals("Api", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddHostedService<VendorApplicationProcessor>();
else if (!vendorProcessingMode.Equals("Functions", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("VendorProcessing:Mode must be 'Api' or 'Functions'.");
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Paste a valid access token. The Bearer prefix is added automatically.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.OperationFilter<AuthorizeCheckOperationFilter>();
});
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:4200", "http://localhost:4300", "http://localhost:4400"])
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // TLS termination must also be enforced by the production hosting platform.
    app.UseHsts();
}

app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapPost("/api/v1/demo/login", async (DemoLoginRequest request, DealoraDbContext db) =>
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var role = string.Empty;
        string? vendorId = null;
        var valid = email == "admin@dealora.demo"
            && request.Password == app.Configuration["DemoAuth:AdminPassword"];
        if (valid) role = "Admin";
        else
        {
            var vendor = await db.Vendors.SingleOrDefaultAsync(x => x.Email == email && x.Status == "Approved");
            valid = vendor is not null && email == "hello@urbantable.demo"
                && request.Password == app.Configuration["DemoAuth:VendorPassword"];
            if (valid) { role = "Vendor"; vendorId = vendor!.Id.ToString(); }
        }
        if (!valid) return Results.Unauthorized();
        var key = app.Configuration["Authentication:DemoSigningKey"]!;
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, email), new(ClaimTypes.Name, email), new(ClaimTypes.Role, role) };
        if (vendorId is not null) claims.Add(new Claim("vendor_id", vendorId));
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(2);
        var jwt = new JwtSecurityToken(issuer: "Dealora.LocalDemo", claims: claims, expires: expires, signingCredentials: credentials);
        return Results.Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(jwt), expiresAt = expires, role });
    }).AllowAnonymous().RequireRateLimiting("auth");
}

app.MapGet("/api/v1/health", () => Results.Ok(new { status = "ok", service = "Dealora.Api", database = databaseProvider }))
    .AllowAnonymous();
app.MapGet("/api/v1/categories", async (DealoraDbContext db) =>
    Results.Ok(await db.Categories.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.DisplayOrder)
        .Select(x => new { x.Id, x.Name, x.Slug, x.Description, x.Icon }).ToListAsync()))
    .AllowAnonymous();
app.MapGet("/api/v1/offers", async (DealoraDbContext db, string? category, string? search) =>
{
    // Keep DateTimeOffset comparisons in memory for SQLite provider compatibility.
    // The demo catalogue is intentionally small; move these predicates back to SQL
    // when the production provider and indexing strategy are finalized.
    var now = DateTimeOffset.UtcNow;
    var offers = await db.Offers.AsNoTracking().Include(x => x.Category).ToListAsync();
    var query = offers.Where(x => x.IsPublished && x.StartsAt <= now && x.EndsAt > now);
    if (!string.IsNullOrWhiteSpace(category))
        query = query.Where(x => x.Category.Slug == category);
    if (!string.IsNullOrWhiteSpace(search))
        query = query.Where(x => x.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
            || x.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
    return Results.Ok(query.OrderByDescending(x => x.IsFeatured).ThenBy(x => x.EndsAt)
        .Select(x => new
        {
            x.Id, x.Title, x.Description, x.MerchantName, CategoryName = x.Category.Name,
            CategorySlug = x.Category.Slug, x.Price, x.OriginalPrice, x.DiscountPercent,
            x.ImageUrl, x.IsFeatured, x.EndsAt, Details = System.Text.Json.JsonSerializer.Deserialize<OfferDetails>(x.DetailsJson)
        }).ToList());
}).AllowAnonymous();
app.MapGet("/api/v1/admin/overview", (DealoraDbContext db) => Results.Ok(new { message = "Admin access granted.", agents = db.Agents.Count(), vendors = db.Vendors.Count(), offers = db.Offers.Count() }))
    .RequireAuthorization("AdminOnly");

app.MapManagementEndpoints();
app.MapVendorOnboardingEndpoints();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DealoraDbContext>();
    // SQLite is the zero-install demo/development store. EnsureCreated creates its schema
    // from the current model; production SQL Server continues to use versioned migrations.
    if (db.Database.IsSqlite())
    {
        await db.Database.EnsureCreatedAsync();
        await EnsureSqliteVendorOnboardingSchemaAsync(db);
    }
    else
        await db.Database.MigrateAsync();

    await DealoraSeed.InitializeAsync(db);
    await DealoraExpandedCatalogSeed.EnsureAsync(db);
}

app.Run();


static async Task EnsureSqliteVendorOnboardingSchemaAsync(DealoraDbContext db)
{
    await db.Database.OpenConnectionAsync();
    try
    {
        var connection = db.Database.GetDbConnection();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "PRAGMA table_info('Vendors')";
            await using var reader = await command.ExecuteReaderAsync();
            var hasPasswordHash = false;
            while (await reader.ReadAsync())
                if (reader.GetString(1).Equals("PasswordHash", StringComparison.OrdinalIgnoreCase)) hasPasswordHash = true;
            await reader.CloseAsync();
            if (!hasPasswordHash)
                await db.Database.ExecuteSqlRawAsync("ALTER TABLE Vendors ADD COLUMN PasswordHash TEXT NOT NULL DEFAULT ''");
            command.CommandText = "PRAGMA table_info('Vendors')";
            await using var secondReader = await command.ExecuteReaderAsync();
            var hasNotificationFlag = false;
            while (await secondReader.ReadAsync())
                if (secondReader.GetString(1).Equals("ApprovalNotificationPending", StringComparison.OrdinalIgnoreCase)) hasNotificationFlag = true;
            await secondReader.CloseAsync();
            if (!hasNotificationFlag)
                await db.Database.ExecuteSqlRawAsync("ALTER TABLE Vendors ADD COLUMN ApprovalNotificationPending INTEGER NOT NULL DEFAULT 0");
        }
        await using (var offerCommand = db.Database.GetDbConnection().CreateCommand())
        {
            offerCommand.CommandText = "PRAGMA table_info('Offers')";
            await using var offerReader = await offerCommand.ExecuteReaderAsync();
            var hasDetailsJson = false;
            while (await offerReader.ReadAsync())
                if (offerReader.GetString(1).Equals("DetailsJson", StringComparison.OrdinalIgnoreCase)) hasDetailsJson = true;
            await offerReader.CloseAsync();
            if (!hasDetailsJson)
                await db.Database.ExecuteSqlRawAsync("ALTER TABLE Offers ADD COLUMN DetailsJson TEXT NOT NULL DEFAULT '{}'");
        }
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS VendorInvitations (
                Id TEXT NOT NULL PRIMARY KEY, Email TEXT NOT NULL, TokenHash TEXT NOT NULL,
                InvitedBy TEXT NOT NULL, CreatedAt TEXT NOT NULL, ExpiresAt TEXT NOT NULL, ConsumedAt TEXT NULL
            );
            CREATE UNIQUE INDEX IF NOT EXISTS IX_VendorInvitations_TokenHash ON VendorInvitations(TokenHash);
            CREATE INDEX IF NOT EXISTS IX_VendorInvitations_Email_ConsumedAt ON VendorInvitations(Email, ConsumedAt);
            CREATE TABLE IF NOT EXISTS VendorApplications (
                Id TEXT NOT NULL PRIMARY KEY, BusinessName TEXT NOT NULL, ContactName TEXT NOT NULL,
                Email TEXT NOT NULL, Phone TEXT NOT NULL, City TEXT NOT NULL, PasswordHash TEXT NOT NULL,
                Status TEXT NOT NULL, ValidationNotes TEXT NOT NULL, ApprovalTokenHash TEXT NOT NULL,
                CreatedAt TEXT NOT NULL, ValidatedAt TEXT NULL, ReviewedAt TEXT NULL, ApprovalTokenExpiresAt TEXT NULL
            );
            CREATE INDEX IF NOT EXISTS IX_VendorApplications_Email ON VendorApplications(Email);
            CREATE INDEX IF NOT EXISTS IX_VendorApplications_ApprovalTokenHash ON VendorApplications(ApprovalTokenHash);
            """);
    }
    finally { await db.Database.CloseConnectionAsync(); }
}

public sealed record DemoLoginRequest(string Email, string Password);

public partial class Program { }
