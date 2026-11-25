SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.ListingViews',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.ListingViews(Id bigint IDENTITY NOT NULL CONSTRAINT PK_ListingViews PRIMARY KEY,OrderId int NOT NULL,Day date NOT NULL,VisitorKey nvarchar(64) NOT NULL);
 CREATE UNIQUE INDEX IX_ListingViews_OrderId_Day_VisitorKey ON dbo.ListingViews(OrderId,Day,VisitorKey);
 CREATE INDEX IX_ListingViews_Day ON dbo.ListingViews(Day);
END;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261125120000_ListingViews')
 INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261125120000_ListingViews',N'10.0.14');
COMMIT;
