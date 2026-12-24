using Dealora.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DealoraDbContext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{o.Authority=builder.Configuration["Authentication:Authority"];o.Audience=builder.Configuration["Authentication:Audience"];o.RequireHttpsMetadata=!builder.Environment.IsDevelopment();});
builder.Services.AddAuthorization(o=>o.AddPolicy("AdminOnly",p=>p.RequireAuthenticatedUser().RequireRole("Admin")));
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
builder.Services.AddCors(o=>o.AddDefaultPolicy(p=>p.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()??["http://localhost:4200"]).AllowAnyHeader().AllowAnyMethod()));
var app=builder.Build();
app.UseSwagger();app.UseSwaggerUI();app.UseCors();app.UseAuthentication();app.UseAuthorization();
app.MapGet("/api/v1/health",()=>Results.Ok(new{status="ok",service="Dealora.Api"}));
app.MapGet("/api/v1/categories",async(DealoraDbContext db)=>Results.Ok(await db.Categories.AsNoTracking().Where(x=>x.IsActive).OrderBy(x=>x.DisplayOrder).Select(x=>new{x.Id,x.Name,x.Slug,x.Description,x.Icon}).ToListAsync()));
app.MapGet("/api/v1/offers",async(DealoraDbContext db,string? category,string? search)=>{
 var q=db.Offers.AsNoTracking().Include(x=>x.Category).Where(x=>x.IsPublished&&x.StartsAt<=DateTimeOffset.UtcNow&&x.EndsAt>DateTimeOffset.UtcNow);
 if(!string.IsNullOrWhiteSpace(category))q=q.Where(x=>x.Category.Slug==category);
 if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Title.Contains(search)||x.Description.Contains(search));
 return Results.Ok(await q.OrderByDescending(x=>x.IsFeatured).ThenBy(x=>x.EndsAt).Select(x=>new{x.Id,x.Title,x.Description,x.MerchantName,CategoryName=x.Category.Name,CategorySlug=x.Category.Slug,x.Price,x.OriginalPrice,x.DiscountPercent,x.ImageUrl,x.IsFeatured,x.EndsAt}).ToListAsync());
});
app.MapGet("/api/v1/admin/overview",()=>Results.Ok(new{message="Admin access granted."})).RequireAuthorization("AdminOnly");
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<DealoraDbContext>();await db.Database.MigrateAsync();await DealoraSeed.InitializeAsync(db);}
app.Run();
