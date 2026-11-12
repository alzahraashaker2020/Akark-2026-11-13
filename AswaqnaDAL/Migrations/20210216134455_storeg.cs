using Microsoft.EntityFrameworkCore.Migrations;

namespace AswaqnaDAL.Migrations
{
    public partial class storeg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sp = @"CREATE PROCEDURE SP_OrderDetails

                              @Country int= null,
    @Government int= null,
    @City int= null,
    @Area int= null,
    @Category int= null,
    @Product int = null,
    @Type int = null
AS
BEGIN
 SET NOCOUNT ON;
            SELECT dbo.Orders.Id, dbo.Orders.Title, dbo.Orders.Description, dbo.Orders.DateIn, dbo.Orders.DateOut, dbo.Orders.State, dbo.Orders.Area_Id, dbo.Orders.Type_Id, dbo.Orders.User_Id, dbo.Orders.Product_Id, 
                         dbo.Orders.Value, dbo.Orders.Latute AS lat, dbo.Orders.Longute AS longu,  dbo.Categories.name AS Category_Name, dbo.Cites.Name AS city_name, 
                         dbo.Countres.Name AS Country_name, dbo.Governorates.Name AS Gover_name, dbo.Areaes.Name AS Area_name, dbo.TypeOfOrders.Name AS Type_name, dbo.Categories.id AS Category_Id, dbo.Cites.Id AS city_Id, 
                         dbo.Countres.Id AS Country_Id, dbo.Governorates.Id AS Gover_Id , dbo.ProductsOrServices.Name AS Product_name
             FROM            dbo.Governorates INNER JOIN
                         dbo.Areaes INNER JOIN
                         dbo.Orders ON dbo.Areaes.Id = dbo.Orders.Area_Id INNER JOIN
                         dbo.TypeOfOrders ON dbo.Orders.Type_Id = dbo.TypeOfOrders.Id INNER JOIN
                         dbo.ProductsOrServices ON dbo.Orders.Product_Id = dbo.ProductsOrServices.id INNER JOIN
                         dbo.Categories ON dbo.ProductsOrServices.categoryID = dbo.Categories.id INNER JOIN
                         dbo.Cites ON dbo.Areaes.CityId = dbo.Cites.Id ON dbo.Governorates.Id = dbo.Cites.GovernmentId INNER JOIN
                         dbo.Countres ON dbo.Governorates.CountryID = dbo.Countres.Id


                         where
                             (@Country is null or Countres.Id = @Country)and
       (@Government is null or Governorates.Id = @Government) and
       (@City is null or Cites.Id = @City) and(@Area is null or Orders.Area_Id = @Area) and(@Category is null or Categories.id = @Category)

     and(Orders.State = 1) and(@Product is null or Orders.Product_Id = @Product) and(@Type is null or Orders.Type_Id = @Type)
end";
            migrationBuilder.Sql(sp);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
