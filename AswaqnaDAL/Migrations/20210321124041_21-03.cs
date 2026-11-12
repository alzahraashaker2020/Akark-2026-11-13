using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class _2103 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppUsers_FetureSubscriptions_Id_FetureSubscription",
                table: "AppUsers");

            migrationBuilder.DropIndex(
                name: "IX_AppUsers_Id_FetureSubscription",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "Id_FetureSubscription",
                table: "AppUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id_FetureSubscription",
                table: "AppUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Id_FetureSubscription",
                table: "AppUsers",
                column: "Id_FetureSubscription");

            migrationBuilder.AddForeignKey(
                name: "FK_AppUsers_FetureSubscriptions_Id_FetureSubscription",
                table: "AppUsers",
                column: "Id_FetureSubscription",
                principalTable: "FetureSubscriptions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
