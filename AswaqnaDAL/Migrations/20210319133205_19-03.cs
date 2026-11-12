using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class _1903 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccepted",
                table: "UserRequests");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "UserRequests",
                newName: "SendedOn");

            migrationBuilder.AddColumn<string>(
                name: "ClientReply",
                table: "UserRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReplayedON",
                table: "UserRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "State",
                table: "UserRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientReply",
                table: "UserRequests");

            migrationBuilder.DropColumn(
                name: "ReplayedON",
                table: "UserRequests");

            migrationBuilder.DropColumn(
                name: "State",
                table: "UserRequests");

            migrationBuilder.RenameColumn(
                name: "SendedOn",
                table: "UserRequests",
                newName: "Date");

            migrationBuilder.AddColumn<bool>(
                name: "IsAccepted",
                table: "UserRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
