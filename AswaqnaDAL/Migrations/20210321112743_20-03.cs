using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class _2003 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Value",
                table: "FetureSubscriptions");

            migrationBuilder.CreateTable(
                name: "AdvCategory",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvCategory", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CLientFeatureSubscriptions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CLientID = table.Column<int>(type: "int", nullable: false),
                    FeatureSUbscriptionID = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    Valuetype = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLientFeatureSubscriptions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CLientFeatureSubscriptions_Clients_CLientID",
                        column: x => x.CLientID,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CLientFeatureSubscriptions_FetureSubscriptions_FeatureSUbscriptionID",
                        column: x => x.FeatureSUbscriptionID,
                        principalTable: "FetureSubscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Advertisment",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Header = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostedON = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RemovedON = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advertisment", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Advertisment_AdvCategory_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "AdvCategory",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AdvImage",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdvertismentID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvImage", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AdvImage_Advertisment_AdvertismentID",
                        column: x => x.AdvertismentID,
                        principalTable: "Advertisment",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Advertisment_CategoryID",
                table: "Advertisment",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_AdvImage_AdvertismentID",
                table: "AdvImage",
                column: "AdvertismentID");

            migrationBuilder.CreateIndex(
                name: "IX_CLientFeatureSubscriptions_CLientID",
                table: "CLientFeatureSubscriptions",
                column: "CLientID");

            migrationBuilder.CreateIndex(
                name: "IX_CLientFeatureSubscriptions_FeatureSUbscriptionID",
                table: "CLientFeatureSubscriptions",
                column: "FeatureSUbscriptionID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdvImage");

            migrationBuilder.DropTable(
                name: "CLientFeatureSubscriptions");

            migrationBuilder.DropTable(
                name: "Advertisment");

            migrationBuilder.DropTable(
                name: "AdvCategory");

            migrationBuilder.AddColumn<double>(
                name: "Value",
                table: "FetureSubscriptions",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
