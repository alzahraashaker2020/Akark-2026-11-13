using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class ClientSaved : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "clientId",
                table: "SavedOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SavedOrders_clientId",
                table: "SavedOrders",
                column: "clientId");

            migrationBuilder.AddForeignKey(
                name: "FK_SavedOrders_Clients_clientId",
                table: "SavedOrders",
                column: "clientId",
                principalTable: "Clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SavedOrders_Clients_clientId",
                table: "SavedOrders");

            migrationBuilder.DropIndex(
                name: "IX_SavedOrders_clientId",
                table: "SavedOrders");

            migrationBuilder.DropColumn(
                name: "clientId",
                table: "SavedOrders");
        }
    }
}
