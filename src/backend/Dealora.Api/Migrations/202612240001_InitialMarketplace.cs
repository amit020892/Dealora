using System;
using Dealora.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Dealora.Api.Migrations;
[DbContext(typeof(DealoraDbContext))]
[Migration("202612240001_InitialMarketplace")]
public partial class InitialMarketplace : Migration
{
 protected override void Up(MigrationBuilder migrationBuilder)
 {
  migrationBuilder.CreateTable(name:"Categories",columns:table=>new
  {
   Id=table.Column<Guid>(type:"uniqueidentifier",nullable:false),
   Name=table.Column<string>(type:"nvarchar(80)",maxLength:80,nullable:false),
   Slug=table.Column<string>(type:"nvarchar(90)",maxLength:90,nullable:false),
   Description=table.Column<string>(type:"nvarchar(max)",nullable:false),
   Icon=table.Column<string>(type:"nvarchar(max)",nullable:false),
   DisplayOrder=table.Column<int>(type:"int",nullable:false),
   IsActive=table.Column<bool>(type:"bit",nullable:false)
  },constraints:table=>table.PrimaryKey("PK_Categories",x=>x.Id));
  migrationBuilder.CreateTable(name:"Offers",columns:table=>new
  {
   Id=table.Column<Guid>(type:"uniqueidentifier",nullable:false),
   Title=table.Column<string>(type:"nvarchar(140)",maxLength:140,nullable:false),
   Description=table.Column<string>(type:"nvarchar(max)",nullable:false),
   MerchantName=table.Column<string>(type:"nvarchar(120)",maxLength:120,nullable:false),
   CategoryId=table.Column<Guid>(type:"uniqueidentifier",nullable:false),
   Price=table.Column<decimal>(type:"decimal(12,2)",precision:12,scale:2,nullable:false),
   OriginalPrice=table.Column<decimal>(type:"decimal(12,2)",precision:12,scale:2,nullable:false),
   DiscountPercent=table.Column<int>(type:"int",nullable:false),
   ImageUrl=table.Column<string>(type:"nvarchar(max)",nullable:false),
   IsFeatured=table.Column<bool>(type:"bit",nullable:false),
   IsPublished=table.Column<bool>(type:"bit",nullable:false),
   StartsAt=table.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false),
   EndsAt=table.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false)
  },constraints:table=>{table.PrimaryKey("PK_Offers",x=>x.Id);table.ForeignKey(name:"FK_Offers_Categories_CategoryId",column:x=>x.CategoryId,principalTable:"Categories",principalColumn:"Id",onDelete:ReferentialAction.Cascade);});
  migrationBuilder.CreateIndex(name:"IX_Categories_Slug",table:"Categories",column:"Slug",unique:true);
  migrationBuilder.CreateIndex(name:"IX_Offers_CategoryId",table:"Offers",column:"CategoryId");
  migrationBuilder.CreateIndex(name:"IX_Offers_IsPublished_StartsAt_EndsAt",table:"Offers",columns:new[]{"IsPublished","StartsAt","EndsAt"});
 }
 protected override void Down(MigrationBuilder migrationBuilder){migrationBuilder.DropTable(name:"Offers");migrationBuilder.DropTable(name:"Categories");}
}
