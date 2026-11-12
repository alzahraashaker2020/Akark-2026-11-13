using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class ClientTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    State = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTypes", x => x.Id);
                    table.CheckConstraint("CK_ClientTypes_Name", "LEN(LTRIM(RTRIM([Name]))) > 0");
                    table.CheckConstraint("CK_ClientTypes_NameEn", "LEN(LTRIM(RTRIM([NameEn]))) > 0");
                });
            migrationBuilder.CreateIndex(name: "IX_ClientTypes_Name", table: "ClientTypes", column: "Name", unique: true);
            migrationBuilder.CreateIndex(name: "IX_ClientTypes_NameEn", table: "ClientTypes", column: "NameEn", unique: true);
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        { migrationBuilder.DropTable(name: "ClientTypes"); }
    }
}
