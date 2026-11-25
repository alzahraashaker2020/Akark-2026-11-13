using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations {
[DbContext(typeof(AswaknaContext)),Migration("20261125120000_ListingViews")]
public class ListingViewsMigration:Migration {
protected override void Up(MigrationBuilder m){m.Sql(@"CREATE TABLE dbo.ListingViews(Id bigint IDENTITY NOT NULL CONSTRAINT PK_ListingViews PRIMARY KEY,OrderId int NOT NULL,Day date NOT NULL,VisitorKey nvarchar(64) NOT NULL);CREATE UNIQUE INDEX IX_ListingViews_OrderId_Day_VisitorKey ON dbo.ListingViews(OrderId,Day,VisitorKey);CREATE INDEX IX_ListingViews_Day ON dbo.ListingViews(Day);");}
protected override void Down(MigrationBuilder m){m.DropTable("ListingViews");}
}}
