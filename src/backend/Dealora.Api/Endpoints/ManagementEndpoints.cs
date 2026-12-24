using System.Security.Claims;
using Dealora.Api.Data;
using Dealora.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Dealora.Api.Endpoints;

public static class ManagementEndpoints
{
 public static IEndpointRouteBuilder MapManagementEndpoints(this IEndpointRouteBuilder app)
 {
  var admin=app.MapGroup("/api/v1/admin").RequireAuthorization("AdminOnly");
  admin.MapGet("/agents", async (DealoraDbContext db) => Results.Ok(await db.Agents.AsNoTracking().OrderBy(x=>x.FullName).Select(x=>new{x.Id,x.FullName,x.Email,x.Phone,x.Region,x.IsActive,x.CreatedAt,VendorCount=x.Vendors.Count}).ToListAsync()));
  admin.MapPost("/agents", async (AgentInput input, DealoraDbContext db) => {
   if(string.IsNullOrWhiteSpace(input.FullName)||string.IsNullOrWhiteSpace(input.Email)) return Results.ValidationProblem(new Dictionary<string,string[]>{{"agent",["Name and email are required."]}});
   var email=input.Email.Trim().ToLowerInvariant(); if(await db.Agents.AnyAsync(x=>x.Email==email)) return Results.Conflict(new{message="An agent with this email already exists."});
   var item=new Agent{FullName=input.FullName.Trim(),Email=email,Phone=input.Phone??"",Region=input.Region??""}; db.Agents.Add(item); await db.SaveChangesAsync(); return Results.Created($"/api/v1/admin/agents/{item.Id}",item);
  });
  admin.MapPut("/agents/{id:guid}", async (Guid id, AgentInput input, DealoraDbContext db) => {
   var item=await db.Agents.FindAsync(id); if(item is null)return Results.NotFound(); item.FullName=input.FullName.Trim();item.Email=input.Email.Trim().ToLowerInvariant();item.Phone=input.Phone??"";item.Region=input.Region??"";item.IsActive=input.IsActive;await db.SaveChangesAsync();return Results.Ok(item);
  });
  admin.MapGet("/vendors", async (DealoraDbContext db) => Results.Ok(await db.Vendors.AsNoTracking().Include(x=>x.Agent).OrderBy(x=>x.BusinessName).Select(x=>new{x.Id,x.BusinessName,x.ContactName,x.Email,x.Phone,x.City,x.Status,x.AgentId,AgentName=x.Agent==null?null:x.Agent.FullName,x.CreatedAt}).ToListAsync()));
  admin.MapPost("/vendors", async (VendorInput input, DealoraDbContext db) => {
   if(string.IsNullOrWhiteSpace(input.BusinessName)||string.IsNullOrWhiteSpace(input.ContactName)||string.IsNullOrWhiteSpace(input.Email))return Results.ValidationProblem(new Dictionary<string,string[]>{{"vendor",["Business, contact and email are required."]}});
   if(input.AgentId.HasValue&&!await db.Agents.AnyAsync(x=>x.Id==input.AgentId))return Results.ValidationProblem(new Dictionary<string,string[]>{{"agentId",["Selected agent does not exist."]}});
   var item=new Vendor{BusinessName=input.BusinessName.Trim(),ContactName=input.ContactName.Trim(),Email=input.Email.Trim().ToLowerInvariant(),Phone=input.Phone??"",City=input.City??"",AgentId=input.AgentId,Status=input.Status??"Pending"};db.Vendors.Add(item);await db.SaveChangesAsync();return Results.Created($"/api/v1/admin/vendors/{item.Id}",item);
  });
  admin.MapPut("/vendors/{id:guid}", async (Guid id, VendorInput input, DealoraDbContext db) => {
   var item=await db.Vendors.FindAsync(id);if(item is null)return Results.NotFound();if(input.AgentId.HasValue&&!await db.Agents.AnyAsync(x=>x.Id==input.AgentId))return Results.ValidationProblem(new Dictionary<string,string[]>{{"agentId",["Selected agent does not exist."]}});
   item.BusinessName=input.BusinessName.Trim();item.ContactName=input.ContactName.Trim();item.Email=input.Email.Trim().ToLowerInvariant();item.Phone=input.Phone??"";item.City=input.City??"";item.AgentId=input.AgentId;item.Status=input.Status??item.Status;await db.SaveChangesAsync();return Results.Ok(item);
  });
  admin.MapGet("/offers", async (DealoraDbContext db)=>Results.Ok(await db.Offers.AsNoTracking().Include(x=>x.Category).Include(x=>x.Vendor).OrderByDescending(x=>x.StartsAt).Select(x=>new{x.Id,x.Title,x.Description,x.MerchantName,x.CategoryId,CategoryName=x.Category.Name,x.VendorId,VendorName=x.Vendor==null?x.MerchantName:x.Vendor.BusinessName,x.Price,x.OriginalPrice,x.DiscountPercent,x.ImageUrl,x.IsFeatured,x.IsPublished,x.Status,x.StartsAt,x.EndsAt}).ToListAsync()));
  admin.MapPost("/offers", async (OfferInput input, DealoraDbContext db)=>await SaveOffer(input,null,db));
  admin.MapPut("/offers/{id:guid}", async (Guid id, OfferInput input, DealoraDbContext db)=>await SaveOffer(input,id,db));
  admin.MapPost("/offers/{id:guid}/approve", async(Guid id,DealoraDbContext db)=>{var item=await db.Offers.FindAsync(id);if(item is null)return Results.NotFound();item.Status="Published";item.IsPublished=true;await db.SaveChangesAsync();return Results.Ok(new{item.Id,item.Status});});
  admin.MapPost("/offers/{id:guid}/reject", async(Guid id,DealoraDbContext db)=>{var item=await db.Offers.FindAsync(id);if(item is null)return Results.NotFound();item.Status="Rejected";item.IsPublished=false;await db.SaveChangesAsync();return Results.Ok(new{item.Id,item.Status});});

  var partner=app.MapGroup("/api/v1/partner").RequireAuthorization("VendorOnly");
  partner.MapGet("/offers", async(ClaimsPrincipal user,DealoraDbContext db)=>{var vendorId=GetVendorId(user);if(vendorId is null)return Results.Forbid();return Results.Ok(await db.Offers.AsNoTracking().Where(x=>x.VendorId==vendorId).Include(x=>x.Category).Select(x=>new{x.Id,x.Title,x.Description,x.CategoryId,CategoryName=x.Category.Name,x.Price,x.OriginalPrice,x.DiscountPercent,x.ImageUrl,x.Status,x.StartsAt,x.EndsAt}).ToListAsync());});
  partner.MapPost("/offers", async(ClaimsPrincipal user,PartnerOfferInput input,DealoraDbContext db)=>{var vendorId=GetVendorId(user);if(vendorId is null)return Results.Forbid();var vendor=await db.Vendors.FindAsync(vendorId);if(vendor is null||vendor.Status!="Approved")return Results.Forbid();var category=await db.Categories.FindAsync(input.CategoryId);if(category is null)return Results.ValidationProblem(new Dictionary<string,string[]>{{"categoryId",["Choose a valid category."]}});if(input.Price<0||input.OriginalPrice<=0||input.Price>input.OriginalPrice||input.EndsAt<=input.StartsAt)return Results.ValidationProblem(new Dictionary<string,string[]>{{"offer",["Check prices and offer dates."]}});var item=new Offer{Title=input.Title,Description=input.Description,MerchantName=vendor.BusinessName,VendorId=vendor.Id,CategoryId=input.CategoryId,Price=input.Price,OriginalPrice=input.OriginalPrice,DiscountPercent=Discount(input.Price,input.OriginalPrice),ImageUrl=input.ImageUrl??"",StartsAt=input.StartsAt,EndsAt=input.EndsAt,IsPublished=false,Status="PendingApproval"};db.Offers.Add(item);await db.SaveChangesAsync();return Results.Created($"/api/v1/partner/offers/{item.Id}",new{item.Id,item.Title,item.Status});});
  return app;
 }
 private static async Task<IResult> SaveOffer(OfferInput input,Guid? id,DealoraDbContext db){
  if(input.Price<0||input.OriginalPrice<=0||input.Price>input.OriginalPrice||input.EndsAt<=input.StartsAt)return Results.ValidationProblem(new Dictionary<string,string[]>{{"offer",["Check prices and offer dates."]}});
  if(!await db.Categories.AnyAsync(x=>x.Id==input.CategoryId))return Results.ValidationProblem(new Dictionary<string,string[]>{{"categoryId",["Choose a valid category."]}});
  if(input.VendorId.HasValue&&!await db.Vendors.AnyAsync(x=>x.Id==input.VendorId))return Results.ValidationProblem(new Dictionary<string,string[]>{{"vendorId",["Choose a valid vendor."]}});
  var item=id.HasValue?await db.Offers.FindAsync(id.Value):null;if(id.HasValue&&item is null)return Results.NotFound();
  item??=new Offer{Title=input.Title,Description=input.Description,MerchantName=input.MerchantName??"Dealora",CategoryId=input.CategoryId,Price=input.Price,OriginalPrice=input.OriginalPrice,DiscountPercent=Discount(input.Price,input.OriginalPrice),StartsAt=input.StartsAt,EndsAt=input.EndsAt};
  item.Title=input.Title;item.Description=input.Description;item.CategoryId=input.CategoryId;item.VendorId=input.VendorId;item.MerchantName=input.MerchantName??(input.VendorId.HasValue?await db.Vendors.Where(x=>x.Id==input.VendorId).Select(x=>x.BusinessName).FirstAsync():"Dealora");item.Price=input.Price;item.OriginalPrice=input.OriginalPrice;item.DiscountPercent=Discount(input.Price,input.OriginalPrice);item.ImageUrl=input.ImageUrl??"";item.IsFeatured=input.IsFeatured;item.StartsAt=input.StartsAt;item.EndsAt=input.EndsAt;item.Status=input.Status??"Draft";item.IsPublished=item.Status=="Published";if(!id.HasValue)db.Offers.Add(item);await db.SaveChangesAsync();return id.HasValue?Results.Ok(new{item.Id,item.Title,item.Status}):Results.Created($"/api/v1/admin/offers/{item.Id}",new{item.Id,item.Title,item.Status});
 }
 private static Guid? GetVendorId(ClaimsPrincipal user)=>Guid.TryParse(user.FindFirstValue("vendor_id"),out var id)?id:null;
 private static int Discount(decimal price,decimal original)=>original<=0?0:(int)Math.Round((original-price)/original*100);
 public sealed record AgentInput(string FullName,string Email,string? Phone,string? Region,bool IsActive=true);
 public sealed record VendorInput(string BusinessName,string ContactName,string Email,string? Phone,string? City,Guid? AgentId,string? Status);
 public sealed record OfferInput(string Title,string Description,string? MerchantName,Guid CategoryId,Guid? VendorId,decimal Price,decimal OriginalPrice,string? ImageUrl,bool IsFeatured,DateTimeOffset StartsAt,DateTimeOffset EndsAt,string? Status);
 public sealed record PartnerOfferInput(string Title,string Description,Guid CategoryId,decimal Price,decimal OriginalPrice,string? ImageUrl,DateTimeOffset StartsAt,DateTimeOffset EndsAt);
}
