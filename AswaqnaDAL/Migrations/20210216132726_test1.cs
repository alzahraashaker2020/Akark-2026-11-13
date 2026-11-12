using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class test1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Features",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    subscr_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    subscr_price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Features", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Fields",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    caption = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    toolAdd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    toolEdit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    toolView = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    maxLength = table.Column<int>(type: "int", nullable: true),
                    minValue = table.Column<int>(type: "int", nullable: true),
                    maxValue = table.Column<double>(type: "float", nullable: true),
                    state = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fields", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Industries",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Industries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Privialge",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Privialge", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeOfOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeOfOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Governorates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Governorates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Governorates_Countres_CountryID",
                        column: x => x.CountryID,
                        principalTable: "Countres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    industryID = table.Column<int>(type: "int", nullable: false),
                    image = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    state = table.Column<bool>(type: "bit", nullable: false),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_Categories_IndustryFields",
                        column: x => x.industryID,
                        principalTable: "Industries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePrivilage",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    PrivilageID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePrivilage", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RolePrivilage_Privialge_PrivilageID",
                        column: x => x.PrivilageID,
                        principalTable: "Privialge",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePrivilage_Role_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptiontypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscriptionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptiontypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscriptiontypes_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GovernmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cites_Governorates_GovernmentId",
                        column: x => x.GovernmentId,
                        principalTable: "Governorates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IndustryCategories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    industryID = table.Column<int>(type: "int", nullable: false),
                    categoryID = table.Column<int>(type: "int", nullable: true),
                    state = table.Column<bool>(type: "bit", nullable: true),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndustryCategories", x => x.id);
                    table.ForeignKey(
                        name: "FK_IndustryCategories_Categories",
                        column: x => x.categoryID,
                        principalTable: "Categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IndustryCategories_IndustryFields",
                        column: x => x.industryID,
                        principalTable: "Industries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductsOrServices",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    categoryID = table.Column<int>(type: "int", nullable: false),
                    image = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    img_byte = table.Column<int>(type: "int", nullable: true),
                    state = table.Column<bool>(type: "bit", nullable: false),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductsOrServices", x => x.id);
                    table.ForeignKey(
                        name: "FK_Products_Categories",
                        column: x => x.categoryID,
                        principalTable: "Categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FetureSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Id_Subscriptiontype = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FetureSubscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FetureSubscriptions_Subscriptiontypes_Id_Subscriptiontype",
                        column: x => x.Id_Subscriptiontype,
                        principalTable: "Subscriptiontypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Areaes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areaes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Areaes_Cites_CityId",
                        column: x => x.CityId,
                        principalTable: "Cites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductFields",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrServID = table.Column<int>(type: "int", nullable: false),
                    fieldID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFields", x => x.id);
                    table.ForeignKey(
                        name: "FK_ProductFields_Fields",
                        column: x => x.fieldID,
                        principalTable: "Fields",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductFields_Products",
                        column: x => x.ProdOrServID,
                        principalTable: "ProductsOrServices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    realName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    password = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    confirmPassword = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    image = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    img_byte = table.Column<byte[]>(type: "image", nullable: true),
                    state = table.Column<bool>(type: "bit", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    roleID = table.Column<int>(type: "int", nullable: true),
                    subscr_date = table.Column<DateTime>(type: "date", nullable: true),
                    Id_FetureSubscription = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.id);
                    table.ForeignKey(
                        name: "FK_AppUsers_FetureSubscriptions_Id_FetureSubscription",
                        column: x => x.Id_FetureSubscription,
                        principalTable: "FetureSubscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Users_Role",
                        column: x => x.roleID,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    industryID = table.Column<int>(type: "int", nullable: false),
                    delete_state = table.Column<bool>(type: "bit", nullable: false),
                    userID = table.Column<int>(type: "int", nullable: true),
                    subscr_date = table.Column<DateTime>(type: "date", nullable: true),
                    subscr_type_by_months = table.Column<int>(type: "int", nullable: true),
                    renew_date = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.id);
                    table.ForeignKey(
                        name: "FK_Clients_IndustryFields",
                        column: x => x.industryID,
                        principalTable: "Industries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Clients_Users",
                        column: x => x.userID,
                        principalTable: "AppUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    State = table.Column<bool>(type: "bit", nullable: false),
                    Area_Id = table.Column<int>(type: "int", nullable: false),
                    Type_Id = table.Column<int>(type: "int", nullable: false),
                    User_Id = table.Column<int>(type: "int", nullable: false),
                    Product_Id = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    Latute = table.Column<double>(type: "float", nullable: false),
                    Longute = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_AppUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AppUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Areaes_Area_Id",
                        column: x => x.Area_Id,
                        principalTable: "Areaes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_ProductsOrServices_Product_Id",
                        column: x => x.Product_Id,
                        principalTable: "ProductsOrServices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_TypeOfOrders_Type_Id",
                        column: x => x.Type_Id,
                        principalTable: "TypeOfOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    userID = table.Column<int>(type: "int", nullable: true),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    date = table.Column<DateTime>(type: "date", nullable: true),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.id);
                    table.ForeignKey(
                        name: "FK_Requests_Users",
                        column: x => x.userID,
                        principalTable: "AppUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeaturesClients",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    feature_id = table.Column<int>(type: "int", nullable: false),
                    client_id = table.Column<int>(type: "int", nullable: false),
                    subscr_period = table.Column<int>(type: "int", nullable: false),
                    subscr_date = table.Column<DateTime>(type: "date", nullable: false),
                    renew_date = table.Column<DateTime>(type: "date", nullable: true),
                    subscr_value = table.Column<double>(type: "float", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturesClients", x => x.id);
                    table.ForeignKey(
                        name: "FK_FeaturesClients_Clients",
                        column: x => x.client_id,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeaturesClients_Features",
                        column: x => x.feature_id,
                        principalTable: "Features",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prodOrServId = table.Column<int>(type: "int", nullable: false),
                    clientId = table.Column<int>(type: "int", nullable: true),
                    image = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    numDays = table.Column<int>(type: "int", nullable: true),
                    displayDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.id);
                    table.ForeignKey(
                        name: "FK_Offers_Clients",
                        column: x => x.clientId,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Offers_ProductsOrServices",
                        column: x => x.prodOrServId,
                        principalTable: "ProductsOrServices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrServeID = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<int>(type: "int", nullable: false),
                    Bad = table.Column<long>(type: "bigint", nullable: false),
                    Pass = table.Column<long>(type: "bigint", nullable: false),
                    Good = table.Column<long>(type: "bigint", nullable: false),
                    VGood = table.Column<long>(type: "bigint", nullable: false),
                    Excellent = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Ratings_Clients_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ratings_ProductsOrServices_ProductOrServeID",
                        column: x => x.ProductOrServeID,
                        principalTable: "ProductsOrServices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FaildsOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFailds = table.Column<int>(type: "int", nullable: false),
                    QtyFailds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaildsOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FaildsOrders_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FaildsOrders_ProductFields_IdFailds",
                        column: x => x.IdFailds,
                        principalTable: "ProductFields",
                        principalColumn: "id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ImageOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Primery = table.Column<bool>(type: "bit", nullable: false),
                    ImageOrderId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImageOrder_Orders_ImageOrderId",
                        column: x => x.ImageOrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductData",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrServID = table.Column<int>(type: "int", nullable: true),
                    clientID = table.Column<int>(type: "int", nullable: true),
                    productFieldID = table.Column<int>(type: "int", nullable: true),
                    Id_Order = table.Column<int>(type: "int", nullable: false),
                    OrdersId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductData", x => x.id);
                    table.ForeignKey(
                        name: "FK_ProductData_Clients",
                        column: x => x.clientID,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductData_Orders_OrdersId",
                        column: x => x.OrdersId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductData_ProductFields",
                        column: x => x.productFieldID,
                        principalTable: "ProductFields",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductData_Products",
                        column: x => x.ProdOrServID,
                        principalTable: "ProductsOrServices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequestDetails",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    prodOrServID = table.Column<int>(type: "int", nullable: false),
                    clientID = table.Column<int>(type: "int", nullable: true),
                    quantity = table.Column<double>(type: "float", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RequestId = table.Column<int>(type: "int", nullable: true),
                    ReceiverSign = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestDetails", x => x.id);
                    table.ForeignKey(
                        name: "FK_RequestDetails_Clients",
                        column: x => x.clientID,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RequestDetails_Products",
                        column: x => x.prodOrServID,
                        principalTable: "ProductsOrServices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RequestDetails_Requests",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Maintenances",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    ProductDataID = table.Column<int>(type: "int", nullable: false),
                    DealerID = table.Column<int>(type: "int", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Desc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maintenances", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Maintenances_AppUsers_UserID",
                        column: x => x.UserID,
                        principalTable: "AppUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Maintenances_Clients_DealerID",
                        column: x => x.DealerID,
                        principalTable: "Clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Maintenances_ProductData_ProductDataID",
                        column: x => x.ProductDataID,
                        principalTable: "ProductData",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Client" },
                    { 3, "User" },
                    { 4, "Supervisor" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Id_FetureSubscription",
                table: "AppUsers",
                column: "Id_FetureSubscription");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_roleID",
                table: "AppUsers",
                column: "roleID");

            migrationBuilder.CreateIndex(
                name: "IX_Users",
                table: "AppUsers",
                column: "id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Areaes_CityId",
                table: "Areaes",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_industryID",
                table: "Categories",
                column: "industryID");

            migrationBuilder.CreateIndex(
                name: "IX_Cites_GovernmentId",
                table: "Cites",
                column: "GovernmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_industryID",
                table: "Clients",
                column: "industryID");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_userID",
                table: "Clients",
                column: "userID");

            migrationBuilder.CreateIndex(
                name: "IX_FaildsOrders_IdFailds",
                table: "FaildsOrders",
                column: "IdFailds");

            migrationBuilder.CreateIndex(
                name: "IX_FaildsOrders_OrderId",
                table: "FaildsOrders",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesClients_client_id",
                table: "FeaturesClients",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesClients_feature_id",
                table: "FeaturesClients",
                column: "feature_id");

            migrationBuilder.CreateIndex(
                name: "IX_FetureSubscriptions_Id_Subscriptiontype",
                table: "FetureSubscriptions",
                column: "Id_Subscriptiontype");

            migrationBuilder.CreateIndex(
                name: "IX_Governorates_CountryID",
                table: "Governorates",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_ImageOrder_ImageOrderId",
                table: "ImageOrder",
                column: "ImageOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryCategories_categoryID",
                table: "IndustryCategories",
                column: "categoryID");

            migrationBuilder.CreateIndex(
                name: "IX_IndustryCategories_industryID",
                table: "IndustryCategories",
                column: "industryID");

            migrationBuilder.CreateIndex(
                name: "IX_Maintenances_DealerID",
                table: "Maintenances",
                column: "DealerID");

            migrationBuilder.CreateIndex(
                name: "IX_Maintenances_ProductDataID",
                table: "Maintenances",
                column: "ProductDataID");

            migrationBuilder.CreateIndex(
                name: "IX_Maintenances_UserID",
                table: "Maintenances",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_clientId",
                table: "Offers",
                column: "clientId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_prodOrServId",
                table: "Offers",
                column: "prodOrServId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Area_Id",
                table: "Orders",
                column: "Area_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Product_Id",
                table: "Orders",
                column: "Product_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Type_Id",
                table: "Orders",
                column: "Type_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_User_Id",
                table: "Orders",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductData_clientID",
                table: "ProductData",
                column: "clientID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductData_OrdersId",
                table: "ProductData",
                column: "OrdersId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductData_ProdOrServID",
                table: "ProductData",
                column: "ProdOrServID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductData_productFieldID",
                table: "ProductData",
                column: "productFieldID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFields_fieldID",
                table: "ProductFields",
                column: "fieldID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductFields_ProdOrServID",
                table: "ProductFields",
                column: "ProdOrServID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductsOrServices_categoryID",
                table: "ProductsOrServices",
                column: "categoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ClientID",
                table: "Ratings",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_ProductOrServeID",
                table: "Ratings",
                column: "ProductOrServeID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetails_clientID",
                table: "RequestDetails",
                column: "clientID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetails_prodOrServID",
                table: "RequestDetails",
                column: "prodOrServID");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDetails_RequestId",
                table: "RequestDetails",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_userID",
                table: "Requests",
                column: "userID");

            migrationBuilder.CreateIndex(
                name: "IX_RolePrivilage_PrivilageID",
                table: "RolePrivilage",
                column: "PrivilageID");

            migrationBuilder.CreateIndex(
                name: "IX_RolePrivilage_RoleID",
                table: "RolePrivilage",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptiontypes_SubscriptionId",
                table: "Subscriptiontypes",
                column: "SubscriptionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FaildsOrders");

            migrationBuilder.DropTable(
                name: "FeaturesClients");

            migrationBuilder.DropTable(
                name: "ImageOrder");

            migrationBuilder.DropTable(
                name: "IndustryCategories");

            migrationBuilder.DropTable(
                name: "Maintenances");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "RequestDetails");

            migrationBuilder.DropTable(
                name: "RolePrivilage");

            migrationBuilder.DropTable(
                name: "Features");

            migrationBuilder.DropTable(
                name: "ProductData");

            migrationBuilder.DropTable(
                name: "Requests");

            migrationBuilder.DropTable(
                name: "Privialge");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "ProductFields");

            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "Areaes");

            migrationBuilder.DropTable(
                name: "TypeOfOrders");

            migrationBuilder.DropTable(
                name: "Fields");

            migrationBuilder.DropTable(
                name: "ProductsOrServices");

            migrationBuilder.DropTable(
                name: "FetureSubscriptions");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "Cites");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Subscriptiontypes");

            migrationBuilder.DropTable(
                name: "Governorates");

            migrationBuilder.DropTable(
                name: "Industries");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropTable(
                name: "Countres");
        }
    }
}
