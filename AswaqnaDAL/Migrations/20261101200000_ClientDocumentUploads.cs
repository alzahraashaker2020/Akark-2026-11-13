using System;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class ClientDocumentUploads : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(name: "ClientDocuments", columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ClientId = table.Column<int>(type: "int", nullable: false),
                ClientTypeDocumentId = table.Column<int>(type: "int", nullable: false),
                SubmittedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                MinFiles = table.Column<int>(type: "int", nullable: false),
                MaxFiles = table.Column<int>(type: "int", nullable: false),
                MaxFileSizeMB = table.Column<int>(type: "int", nullable: false),
                AllowImages = table.Column<bool>(type: "bit", nullable: false),
                AllowPdf = table.Column<bool>(type: "bit", nullable: false),
                RequireExpiryDate = table.Column<bool>(type: "bit", nullable: false),
                SubmittedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiryDate = table.Column<DateTime>(type: "date", nullable: true),
                ReviewedByUserId = table.Column<int>(type: "int", nullable: true),
                ReviewedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                ReviewNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
            }, constraints: table =>
            {
                table.PrimaryKey("PK_ClientDocuments", x => x.Id);
                table.ForeignKey("FK_ClientDocuments_Clients_ClientId", x => x.ClientId, "Clients", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_ClientDocuments_ClientTypeDocuments_ClientTypeDocumentId", x => x.ClientTypeDocumentId, "ClientTypeDocuments", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_ClientDocuments_AppUsers_SubmittedByUserId", x => x.SubmittedByUserId, "AppUsers", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_ClientDocuments_AppUsers_ReviewedByUserId", x => x.ReviewedByUserId, "AppUsers", "Id", onDelete: ReferentialAction.Restrict);
                table.CheckConstraint("CK_ClientDocuments_Status", "[Status] IN (0,1,2)");
                table.CheckConstraint("CK_ClientDocuments_Version", "[Version] >= 1");
                table.CheckConstraint("CK_ClientDocuments_Files", "[MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50");
                table.CheckConstraint("CK_ClientDocuments_Size", "[MaxFileSizeMB] BETWEEN 1 AND 25");
                table.CheckConstraint("CK_ClientDocuments_Formats", "[AllowImages] = 1 OR [AllowPdf] = 1");
                table.CheckConstraint("CK_ClientDocuments_Review", "([Status] = 0 AND [ReviewedByUserId] IS NULL AND [ReviewedOn] IS NULL) OR ([Status] IN (1,2) AND [ReviewedByUserId] IS NOT NULL AND [ReviewedOn] IS NOT NULL AND ([Status] = 1 OR ([ReviewNote] IS NOT NULL AND LEN(LTRIM(RTRIM([ReviewNote]))) > 0)))");
            });
            migrationBuilder.CreateIndex(name: "IX_ClientDocuments_ClientId_ClientTypeDocumentId_Version", table: "ClientDocuments", columns: new[] { "ClientId", "ClientTypeDocumentId", "Version" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_ClientDocuments_ClientTypeDocumentId", table: "ClientDocuments", column: "ClientTypeDocumentId");
            migrationBuilder.CreateIndex(name: "IX_ClientDocuments_SubmittedByUserId", table: "ClientDocuments", column: "SubmittedByUserId");
            migrationBuilder.CreateIndex(name: "IX_ClientDocuments_ReviewedByUserId", table: "ClientDocuments", column: "ReviewedByUserId");
            migrationBuilder.CreateTable(name: "ClientDocumentFiles", columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ClientDocumentId = table.Column<int>(type: "int", nullable: false),
                Length = table.Column<long>(type: "bigint", nullable: false),
                StorageName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                OriginalName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FileHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
            }, constraints: table =>
            {
                table.PrimaryKey("PK_ClientDocumentFiles", x => x.Id);
                table.ForeignKey("FK_ClientDocumentFiles_ClientDocuments_ClientDocumentId", x => x.ClientDocumentId, "ClientDocuments", "Id", onDelete: ReferentialAction.Restrict);
                table.CheckConstraint("CK_ClientDocumentFiles_Length", "[Length] > 0 AND [Length] <= 26214400");
            });
            migrationBuilder.CreateIndex(name: "IX_ClientDocumentFiles_ClientDocumentId", table: "ClientDocumentFiles", column: "ClientDocumentId");
            migrationBuilder.CreateIndex(name: "IX_ClientDocumentFiles_StorageName", table: "ClientDocumentFiles", column: "StorageName", unique: true);
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        { migrationBuilder.DropTable(name: "ClientDocumentFiles"); migrationBuilder.DropTable(name: "ClientDocuments"); }
    }
}
