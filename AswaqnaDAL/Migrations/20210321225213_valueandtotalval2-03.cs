using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class valueandtotalval203 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                table: "CLientFeatureSubscriptions",
                newName: "TotalValue");

            migrationBuilder.AddColumn<double>(
                name: "Value",
                table: "FetureSubscriptions",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Value",
                table: "FetureSubscriptions");

            migrationBuilder.RenameColumn(
                name: "TotalValue",
                table: "CLientFeatureSubscriptions",
                newName: "Value");
        }
    }
}
