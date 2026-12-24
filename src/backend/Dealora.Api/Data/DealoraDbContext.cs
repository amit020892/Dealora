using Dealora.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Dealora.Api.Data;
public sealed class DealoraDbContext(DbContextOptions<DealoraDbContext> options) : DbContext(options)
{
 public DbSet<Category> Categories => Set<Category>();
 public DbSet<Offer> Offers => Set<Offer>();
 public DbSet<Agent> Agents => Set<Agent>();
 public DbSet<Vendor> Vendors => Set<Vendor>();
 public DbSet<VendorInvitation> VendorInvitations => Set<VendorInvitation>();
 public DbSet<VendorApplication> VendorApplications => Set<VendorApplication>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
  modelBuilder.Entity<Category>(e => { e.HasKey(x=>x.Id); e.Property(x=>x.Name).HasMaxLength(80).IsRequired(); e.Property(x=>x.Slug).HasMaxLength(90).IsRequired(); e.HasIndex(x=>x.Slug).IsUnique(); });
  modelBuilder.Entity<Agent>(e => { e.HasKey(x=>x.Id); e.Property(x=>x.FullName).HasMaxLength(120).IsRequired(); e.Property(x=>x.Email).HasMaxLength(180).IsRequired(); e.HasIndex(x=>x.Email).IsUnique(); });
  modelBuilder.Entity<VendorInvitation>(e => { e.HasKey(x=>x.Id); e.HasIndex(x=>x.TokenHash).IsUnique(); e.HasIndex(x=>new{x.Email,x.ConsumedAt}); });
  modelBuilder.Entity<VendorApplication>(e => { e.HasKey(x=>x.Id); e.HasIndex(x=>x.Email); e.HasIndex(x=>x.ApprovalTokenHash); e.Property(x=>x.Status).HasMaxLength(40).IsRequired(); });
  modelBuilder.Entity<Vendor>(e => { e.HasKey(x=>x.Id); e.Property(x=>x.BusinessName).HasMaxLength(160).IsRequired(); e.Property(x=>x.Email).HasMaxLength(180).IsRequired(); e.Property(x=>x.Status).HasMaxLength(30).IsRequired(); e.HasOne(x=>x.Agent).WithMany(x=>x.Vendors).HasForeignKey(x=>x.AgentId).OnDelete(DeleteBehavior.SetNull); });
  modelBuilder.Entity<Offer>(e => { e.HasKey(x=>x.Id); e.Property(x=>x.Title).HasMaxLength(140).IsRequired(); e.Property(x=>x.MerchantName).HasMaxLength(120).IsRequired(); e.Property(x=>x.Price).HasPrecision(12,2); e.Property(x=>x.OriginalPrice).HasPrecision(12,2); e.Property(x=>x.Status).HasMaxLength(30).IsRequired(); e.HasOne(x=>x.Category).WithMany(x=>x.Offers).HasForeignKey(x=>x.CategoryId); e.HasOne(x=>x.Vendor).WithMany(x=>x.Offers).HasForeignKey(x=>x.VendorId).OnDelete(DeleteBehavior.SetNull); e.HasIndex(x=>new{x.IsPublished,x.StartsAt,x.EndsAt}); });
 }
}
public static class DealoraSeed
{
 public static async Task InitializeAsync(DealoraDbContext db)
 {
  if(await db.Categories.AnyAsync()) return;
  var food=new Category{Name="Food & Dining",Slug="food-dining",Description="Restaurants, cafes and delicious experiences",Icon="utensils",DisplayOrder=1};
  var wellness=new Category{Name="Beauty & Wellness",Slug="beauty-wellness",Description="Recharge, relax and feel your best",Icon="sparkles",DisplayOrder=2};
  var shopping=new Category{Name="Shopping",Slug="shopping",Description="Everyday finds and special savings",Icon="shopping-bag",DisplayOrder=3};
  var experiences=new Category{Name="Experiences",Slug="experiences",Description="Make memories with something new",Icon="ticket",DisplayOrder=4};
  db.Categories.AddRange(food,wellness,shopping,experiences);
  var agent=new Agent{FullName="Aarav Sharma",Email="aarav@dealora.demo",Phone="+91 98765 01010",Region="Patna"};
  var vendor=new Vendor{BusinessName="The Urban Table",ContactName="Riya Verma",Email="hello@urbantable.demo",Phone="+91 98765 02020",City="Patna",Status="Approved",PasswordHash=Dealora.Api.Endpoints.VendorOnboardingEndpoints.HashPassword("DealoraDemo!2026"),Agent=agent};
  db.Agents.Add(agent); db.Vendors.Add(vendor);
  var start=DateTimeOffset.UtcNow.AddDays(-1); var end=DateTimeOffset.UtcNow.AddDays(30);
  db.Offers.AddRange(
   new Offer{Title="A delicious meal for two",Description="Enjoy a curated dining experience with a special menu for two.",MerchantName="The Urban Table",Category=food,Vendor=vendor,Price=799,OriginalPrice=1200,DiscountPercent=33,ImageUrl="https://images.unsplash.com/photo-1414235077428-338989a2e8c0?w=900",IsFeatured=true,StartsAt=start,EndsAt=end,Status="Published"},
   new Offer{Title="Coffee & dessert combo",Description="Your favourite coffee paired with a freshly prepared dessert.",MerchantName="Brew & Bean",Category=food,Price=249,OriginalPrice=399,DiscountPercent=38,ImageUrl="https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=900",StartsAt=start,EndsAt=end,Status="Published"},
   new Offer{Title="Relaxing spa escape",Description="Unwind with a rejuvenating wellness session.",MerchantName="Serenity Studio",Category=wellness,Price=999,OriginalPrice=1600,DiscountPercent=38,ImageUrl="https://images.unsplash.com/photo-1540555700478-4be289fbecef?w=900",IsFeatured=true,StartsAt=start,EndsAt=end,Status="Published"},
   new Offer{Title="A little something special",Description="Discover a new-season collection with an exclusive saving.",MerchantName="The Edit Store",Category=shopping,Price=599,OriginalPrice=899,DiscountPercent=33,ImageUrl="https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=900",StartsAt=start,EndsAt=end,Status="Published"},
   new Offer{Title="A weekend to remember",Description="Try a new local experience and make the weekend count.",MerchantName="Weekend Collective",Category=experiences,Price=499,OriginalPrice=750,DiscountPercent=33,ImageUrl="https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?w=900",StartsAt=start,EndsAt=end,Status="Published"});
  await db.SaveChangesAsync();
 }
}
