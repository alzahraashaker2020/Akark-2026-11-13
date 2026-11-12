using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class DocumentRequirements : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(name: "DocumentTypes", columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                State = table.Column<bool>(type: "bit", nullable: false)
            }, constraints: table =>
            {
                table.PrimaryKey("PK_DocumentTypes", x => x.Id);
                table.CheckConstraint("CK_DocumentTypes_Name", "LEN(LTRIM(RTRIM([Name]))) > 0");
                table.CheckConstraint("CK_DocumentTypes_NameEn", "LEN(LTRIM(RTRIM([NameEn]))) > 0");
            });
            migrationBuilder.CreateIndex(name: "IX_DocumentTypes_Name", table: "DocumentTypes", column: "Name", unique: true);
            migrationBuilder.CreateIndex(name: "IX_DocumentTypes_NameEn", table: "DocumentTypes", column: "NameEn", unique: true);
            migrationBuilder.CreateTable(name: "ClientTypeDocuments", columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ClientTypeId = table.Column<int>(type: "int", nullable: false),
                DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                MinFiles = table.Column<int>(type: "int", nullable: false),
                MaxFiles = table.Column<int>(type: "int", nullable: false),
                MaxFileSizeMB = table.Column<int>(type: "int", nullable: false),
                IsRequired = table.Column<bool>(type: "bit", nullable: false),
                AllowImages = table.Column<bool>(type: "bit", nullable: false),
                AllowPdf = table.Column<bool>(type: "bit", nullable: false),
                RequireExpiryDate = table.Column<bool>(type: "bit", nullable: false),
                State = table.Column<bool>(type: "bit", nullable: false),
            }, constraints: table =>
            {
                table.PrimaryKey("PK_ClientTypeDocuments", x => x.Id);
                table.ForeignKey("FK_ClientTypeDocuments_ClientTypes_ClientTypeId", x => x.ClientTypeId, "ClientTypes", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_ClientTypeDocuments_DocumentTypes_DocumentTypeId", x => x.DocumentTypeId, "DocumentTypes", "Id", onDelete: ReferentialAction.Restrict);
                table.CheckConstraint("CK_ClientTypeDocuments_Files", "[MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50");
                table.CheckConstraint("CK_ClientTypeDocuments_Size", "[MaxFileSizeMB] >= 1 AND [MaxFileSizeMB] <= 25");
                table.CheckConstraint("CK_ClientTypeDocuments_Formats", "[AllowImages] = 1 OR [AllowPdf] = 1");
            });
            migrationBuilder.CreateIndex(name: "IX_ClientTypeDocuments_ClientTypeId_DocumentTypeId", table: "ClientTypeDocuments", columns: new[] { "ClientTypeId", "DocumentTypeId" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_ClientTypeDocuments_DocumentTypeId", table: "ClientTypeDocuments", column: "DocumentTypeId");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        { migrationBuilder.DropTable(name: "ClientTypeDocuments"); migrationBuilder.DropTable(name: "DocumentTypes"); }
    }
}
