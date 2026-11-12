using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class changeState : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRequest_AppUsers_UserId",
                table: "UserRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRequest_Clients_ClientId",
                table: "UserRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRequest_Orders_OrderId",
                table: "UserRequest");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRequest",
                table: "UserRequest");

            migrationBuilder.RenameTable(
                name: "UserRequest",
                newName: "UserRequests");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "UserRequests",
                newName: "IsAccepted");

            migrationBuilder.RenameIndex(
                name: "IX_UserRequest_UserId",
                table: "UserRequests",
                newName: "IX_UserRequests_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRequest_OrderId",
                table: "UserRequests",
                newName: "IX_UserRequests_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRequest_ClientId",
                table: "UserRequests",
                newName: "IX_UserRequests_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRequests",
                table: "UserRequests",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRequests_AppUsers_UserId",
                table: "UserRequests",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRequests_Clients_ClientId",
                table: "UserRequests",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRequests_Orders_OrderId",
                table: "UserRequests",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRequests_AppUsers_UserId",
                table: "UserRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRequests_Clients_ClientId",
                table: "UserRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRequests_Orders_OrderId",
                table: "UserRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRequests",
                table: "UserRequests");

            migrationBuilder.RenameTable(
                name: "UserRequests",
                newName: "UserRequest");

            migrationBuilder.RenameColumn(
                name: "IsAccepted",
                table: "UserRequest",
                newName: "State");

            migrationBuilder.RenameIndex(
                name: "IX_UserRequests_UserId",
                table: "UserRequest",
                newName: "IX_UserRequest_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRequests_OrderId",
                table: "UserRequest",
                newName: "IX_UserRequest_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRequests_ClientId",
                table: "UserRequest",
                newName: "IX_UserRequest_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRequest",
                table: "UserRequest",
                column: "RequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRequest_AppUsers_UserId",
                table: "UserRequest",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRequest_Clients_ClientId",
                table: "UserRequest",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRequest_Orders_OrderId",
                table: "UserRequest",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
