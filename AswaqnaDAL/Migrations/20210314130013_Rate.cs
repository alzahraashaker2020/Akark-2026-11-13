using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class Rate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bad",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "Excellent",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "Good",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "Pass",
                table: "Ratings");

            migrationBuilder.DropColumn(
                name: "VGood",
                table: "Ratings");

            migrationBuilder.AddColumn<int>(
                name: "Rate",
                table: "Ratings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rate",
                table: "Ratings");

            migrationBuilder.AddColumn<long>(
                name: "Bad",
                table: "Ratings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Excellent",
                table: "Ratings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Good",
                table: "Ratings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Pass",
                table: "Ratings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "VGood",
                table: "Ratings",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
