using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations {
[DbContext(typeof(AswaknaContext)),Migration("20261125230000_AdvertisingTargets")]
public class AdvertisingTargetsMigration:Migration {
protected override void Up(MigrationBuilder m){m.Sql(@"SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
IF COL_LENGTH('dbo.AdvertisingServices','PricePerArea') IS NULL ALTER TABLE dbo.AdvertisingServices ADD PricePerArea bit NOT NULL CONSTRAINT DF_AdvertisingServices_PricePerArea DEFAULT(0);
IF COL_LENGTH('dbo.AdvertisingRequests','PricePerArea') IS NULL ALTER TABLE dbo.AdvertisingRequests ADD PricePerArea bit NOT NULL CONSTRAINT DF_AdvertisingRequests_PricePerArea DEFAULT(0);
IF COL_LENGTH('dbo.AdvertisingRequests','UnitPrice') IS NULL ALTER TABLE dbo.AdvertisingRequests ADD UnitPrice decimal(18,2) NULL;
IF OBJECT_ID('dbo.AdvertisingRequestAreas','U') IS NULL BEGIN
CREATE TABLE dbo.AdvertisingRequestAreas(Id int IDENTITY PRIMARY KEY,RequestId int NOT NULL,AreaId int NOT NULL,CONSTRAINT FK_AdvertisingRequestAreas_Request FOREIGN KEY(RequestId) REFERENCES dbo.AdvertisingRequests(Id) ON DELETE CASCADE,CONSTRAINT FK_AdvertisingRequestAreas_Area FOREIGN KEY(AreaId) REFERENCES dbo.Areaes(Id));
CREATE UNIQUE INDEX IX_AdvertisingRequestAreas_RequestId_AreaId ON dbo.AdvertisingRequestAreas(RequestId,AreaId);
CREATE INDEX IX_AdvertisingRequestAreas_AreaId ON dbo.AdvertisingRequestAreas(AreaId);
END;
INSERT dbo.AdvertisingRequestAreas(RequestId,AreaId) SELECT r.Id,r.AreaId FROM dbo.AdvertisingRequests r WHERE r.Kind IN ('bannerarea','campaign') AND r.AreaId IS NOT NULL AND EXISTS(SELECT 1 FROM dbo.Areaes a WHERE a.Id=r.AreaId) AND NOT EXISTS(SELECT 1 FROM dbo.AdvertisingRequestAreas a WHERE a.RequestId=r.Id AND a.AreaId=r.AreaId);
");}
protected override void Down(MigrationBuilder m){m.DropTable("AdvertisingRequestAreas");m.DropColumn("PricePerArea","AdvertisingServices");m.DropColumn("PricePerArea","AdvertisingRequests");m.DropColumn("UnitPrice","AdvertisingRequests");}
}}
