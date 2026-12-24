using Dealora.Api.Data;
using Dealora.Api.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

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
        options.Authority = builder.Configuration["Authentication:Authority"];
        options.Audience = builder.Configuration["Authentication:Audience"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireAuthenticatedUser().RequireRole("Admin"));
    options.AddPolicy("VendorOnly", policy => policy.RequireAuthenticatedUser().RequireRole("Vendor"));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:4200"])
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/v1/health", () => Results.Ok(new { status = "ok", service = "Dealora.Api", database = databaseProvider }));
app.MapGet("/api/v1/categories", async (DealoraDbContext db) =>
    Results.Ok(await db.Categories.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.DisplayOrder)
        .Select(x => new { x.Id, x.Name, x.Slug, x.Description, x.Icon }).ToListAsync()));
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
            x.ImageUrl, x.IsFeatured, x.EndsAt
        }).ToList());
});
app.MapGet("/api/v1/admin/overview", (DealoraDbContext db) => Results.Ok(new { message = "Admin access granted.", agents = db.Agents.Count(), vendors = db.Vendors.Count(), offers = db.Offers.Count() }))
    .RequireAuthorization("AdminOnly");

app.MapManagementEndpoints();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DealoraDbContext>();
    // SQLite is the zero-install demo/development store. EnsureCreated creates its schema
    // from the current model; production SQL Server continues to use versioned migrations.
    if (db.Database.IsSqlite())
        await db.Database.EnsureCreatedAsync();
    else
        await db.Database.MigrateAsync();

    await DealoraSeed.InitializeAsync(db);
}

app.Run();
