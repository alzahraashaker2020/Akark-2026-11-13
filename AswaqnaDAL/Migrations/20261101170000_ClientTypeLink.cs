using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class ClientTypeLink : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(name: "ClientTypeId", table: "Clients", type: "int", nullable: true);
            migrationBuilder.CreateIndex(name: "IX_Clients_ClientTypeId", table: "Clients", column: "ClientTypeId");
            migrationBuilder.AddForeignKey(name: "FK_Clients_ClientTypes_ClientTypeId", table: "Clients", column: "ClientTypeId", principalTable: "ClientTypes", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Clients_ClientTypes_ClientTypeId", table: "Clients");
            migrationBuilder.DropIndex(name: "IX_Clients_ClientTypeId", table: "Clients");
            migrationBuilder.DropColumn(name: "ClientTypeId", table: "Clients");
        }
    }
}
