using Dealora.Api.Data;
using Dealora.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
namespace Dealora.Api.Migrations;
[DbContext(typeof(DealoraDbContext))]
partial class DealoraDbContextModelSnapshot : ModelSnapshot
{
 protected override void BuildModel(ModelBuilder modelBuilder)
 {
  modelBuilder.HasAnnotation("ProductVersion","10.0.0");
  modelBuilder.Entity<Category>(b=>{b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(max)");b.Property<int>("DisplayOrder").HasColumnType("int");b.Property<string>("Icon").IsRequired().HasColumnType("nvarchar(max)");b.Property<bool>("IsActive").HasColumnType("bit");b.Property<string>("Name").IsRequired().HasMaxLength(80).HasColumnType("nvarchar(80)");b.Property<string>("Slug").IsRequired().HasMaxLength(90).HasColumnType("nvarchar(90)");b.HasKey("Id");b.HasIndex("Slug").IsUnique();b.ToTable("Categories");});
  modelBuilder.Entity<Offer>(b=>{b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");b.Property<Guid>("CategoryId").HasColumnType("uniqueidentifier");b.Property<int>("DiscountPercent").HasColumnType("int");b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(max)");b.Property<string>("DetailsJson").IsRequired().HasColumnType("nvarchar(max)");b.Property<DateTimeOffset>("EndsAt").HasColumnType("datetimeoffset");b.Property<string>("ImageUrl").IsRequired().HasColumnType("nvarchar(max)");b.Property<bool>("IsFeatured").HasColumnType("bit");b.Property<bool>("IsPublished").HasColumnType("bit");b.Property<string>("MerchantName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");b.Property<decimal>("OriginalPrice").HasPrecision(12,2).HasColumnType("decimal(12,2)");b.Property<decimal>("Price").HasPrecision(12,2).HasColumnType("decimal(12,2)");b.Property<DateTimeOffset>("StartsAt").HasColumnType("datetimeoffset");b.Property<string>("Title").IsRequired().HasMaxLength(140).HasColumnType("nvarchar(140)");b.HasKey("Id");b.HasIndex("CategoryId");b.HasIndex("IsPublished","StartsAt","EndsAt");b.ToTable("Offers");});
  modelBuilder.Entity<Offer>().HasOne(x=>x.Category).WithMany(x=>x.Offers).HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Cascade).IsRequired();
 }
}
