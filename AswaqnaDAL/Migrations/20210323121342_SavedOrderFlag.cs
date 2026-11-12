using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class SavedOrderFlag : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSaved",
                table: "SavedOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSaved",
                table: "SavedOrders");
        }
    }
}
