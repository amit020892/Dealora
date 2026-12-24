using System;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Dealora.Api.Migrations;
public partial class InitialMarketplace : Migration
{
 protected override void Up(MigrationBuilder migrationBuilder)
 {
  migrationBuilder.CreateTable(name:"Categories",columns:table=>new{id=table.Column<Guid>(type:"uniqueidentifier",nullable:false),name=table.Column<string>(type:"nvarchar(80)",maxLength:80,nullable:false),slug=table.Column<string>(type:"nvarchar(90)",maxLength:90,nullable:false),description=table.Column<string>(type:"nvarchar(max)",nullable:false),icon=table.Column<string>(type:"nvarchar(max)",nullable:false),displayOrder=table.Column<int>(type:"int",nullable:false),isActive=table.Column<bool>(type:"bit",nullable:false)},constraints:table=>table.PrimaryKey("PK_Categories",x=>x.id));
  migrationBuilder.CreateTable(name:"Offers",columns:table=>new{id=table.Column<Guid>(type:"uniqueidentifier",nullable:false),title=table.Column<string>(type:"nvarchar(140)",maxLength:140,nullable:false),description=table.Column<string>(type:"nvarchar(max)",nullable:false),merchantName=table.Column<string>(type:"nvarchar(120)",maxLength:120,nullable:false),categoryId=table.Column<Guid>(type:"uniqueidentifier",nullable:false),price=table.Column<decimal>(type:"decimal(12,2)",precision:12,scale:2,nullable:false),originalPrice=table.Column<decimal>(type:"decimal(12,2)",precision:12,scale:2,nullable:false),discountPercent=table.Column<int>(type:"int",nullable:false),imageUrl=table.Column<string>(type:"nvarchar(max)",nullable:false),isFeatured=table.Column<bool>(type:"bit",nullable:false),isPublished=table.Column<bool>(type:"bit",nullable:false),startsAt=table.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false),endsAt=table.Column<DateTimeOffset>(type:"datetimeoffset",nullable:false)},constraints:table=>{table.PrimaryKey("PK_Offers",x=>x.id);table.ForeignKey("FK_Offers_Categories_categoryId","Offers","Categories","categoryId",onDelete:ReferentialAction.Cascade);});
  migrationBuilder.CreateIndex(name:"IX_Categories_slug",table:"Categories",column:"slug",unique:true);
  migrationBuilder.CreateIndex(name:"IX_Offers_categoryId",table:"Offers",column:"categoryId");
  migrationBuilder.CreateIndex(name:"IX_Offers_isPublished_startsAt_endsAt",table:"Offers",columns:new[]{"isPublished","startsAt","endsAt"});
 }
 protected override void Down(MigrationBuilder migrationBuilder){migrationBuilder.DropTable(name:"Offers");migrationBuilder.DropTable(name:"Categories");}
}
