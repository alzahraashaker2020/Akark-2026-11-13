using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations {
[DbContext(typeof(AswaknaContext)),Migration("20261125170000_CommercialEntitlements")]
public class CommercialEntitlementsMigration:Migration {
protected override void Up(MigrationBuilder m){m.Sql(@"SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;

IF COL_LENGTH('dbo.FetureSubscriptions','ProjectLimit') IS NULL ALTER TABLE dbo.FetureSubscriptions ADD ProjectLimit int NOT NULL CONSTRAINT DF_FetureSubscriptions_ProjectLimit DEFAULT(0);
IF COL_LENGTH('dbo.FetureSubscriptions','MonthlyHomepageCredits') IS NULL ALTER TABLE dbo.FetureSubscriptions ADD MonthlyHomepageCredits int NOT NULL CONSTRAINT DF_FetureSubscriptions_HomeCredits DEFAULT(0);
IF COL_LENGTH('dbo.CLientFeatureSubscriptions','ProjectLimit') IS NULL ALTER TABLE dbo.CLientFeatureSubscriptions ADD ProjectLimit int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_ProjectLimit DEFAULT(0);
IF COL_LENGTH('dbo.CLientFeatureSubscriptions','MonthlyHomepageCredits') IS NULL ALTER TABLE dbo.CLientFeatureSubscriptions ADD MonthlyHomepageCredits int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_HomeCredits DEFAULT(0);
IF COL_LENGTH('dbo.Clients','AccountManagerUserId') IS NULL ALTER TABLE dbo.Clients ADD AccountManagerUserId int NULL;
IF OBJECT_ID('dbo.ProjectUnits','U') IS NULL BEGIN
 CREATE TABLE dbo.ProjectUnits(Id int IDENTITY PRIMARY KEY,AdvertisingRequestId int NOT NULL,OrderId int NOT NULL);
 CREATE UNIQUE INDEX IX_ProjectUnits_AdvertisingRequestId_OrderId ON dbo.ProjectUnits(AdvertisingRequestId,OrderId);
END;
");}
protected override void Down(MigrationBuilder m){m.DropColumn("AccountManagerUserId","Clients");m.DropTable("ProjectUnits");m.DropColumn("ProjectLimit","FetureSubscriptions");m.DropColumn("MonthlyHomepageCredits","FetureSubscriptions");m.DropColumn("ProjectLimit","CLientFeatureSubscriptions");m.DropColumn("MonthlyHomepageCredits","CLientFeatureSubscriptions");}
}}
