using Dealora.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Dealora.Api.Migrations;
[DbContext(typeof(DealoraDbContext))]
[Migration("202612240002_AddOfferDetails")]
public partial class AddOfferDetails : Migration
{
 protected override void Up(MigrationBuilder migrationBuilder)
 {
  migrationBuilder.AddColumn<string>(name:"DetailsJson",table:"Offers",type:"nvarchar(max)",nullable:false,defaultValue:"{}");
 }
 protected override void Down(MigrationBuilder migrationBuilder)
 {
  migrationBuilder.DropColumn(name:"DetailsJson",table:"Offers");
 }
}
