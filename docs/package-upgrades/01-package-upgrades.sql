SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
BEGIN TRANSACTION;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WITH(UPDLOCK,HOLDLOCK) WHERE MigrationId=N'20261102140000_PackageUpgradeRequests')
BEGIN
 IF OBJECT_ID(N'dbo.ClientPackageRequests',N'U') IS NOT NULL THROW 51000,'Upgrade table exists without matching migration; inspect schema before continuing.',1;
CREATE TABLE dbo.ClientPackageRequests(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientPackageRequests PRIMARY KEY,
 ClientId int NOT NULL,RequestedByUserId int NOT NULL,PlanId int NOT NULL,
 PlanName nvarchar(150) NOT NULL,PlanNameEn nvarchar(150) NOT NULL,BillingPeriodMonths int NOT NULL,
 PriceBeforeTax decimal(18,2) NOT NULL,TaxRate decimal(5,2) NOT NULL,TotalAmount decimal(18,2) NOT NULL,Currency nvarchar(3) NOT NULL,
 OperationKey nvarchar(80) NOT NULL,Status int NOT NULL,CreatedOn datetime2 NOT NULL,ReviewedOn datetime2 NULL,ReviewedByUserId int NULL,ReviewNote nvarchar(1000) NULL,ClientSubscriptionId int NULL,RowVersion rowversion NOT NULL,
 CONSTRAINT FK_ClientPackageRequests_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(Id),
 CONSTRAINT FK_ClientPackageRequests_AppUsers_RequestedByUserId FOREIGN KEY(RequestedByUserId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT FK_ClientPackageRequests_AppUsers_ReviewedByUserId FOREIGN KEY(ReviewedByUserId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT FK_ClientPackageRequests_FetureSubscriptions_PlanId FOREIGN KEY(PlanId) REFERENCES dbo.FetureSubscriptions(Id),
 CONSTRAINT FK_ClientPackageRequests_CLientFeatureSubscriptions_ClientSubscriptionId FOREIGN KEY(ClientSubscriptionId) REFERENCES dbo.CLientFeatureSubscriptions(ID),
 CONSTRAINT CK_ClientPackageRequests_Values CHECK([Status] IN (0,1,2) AND [BillingPeriodMonths] IN (1,3,12) AND [PriceBeforeTax]>=0 AND [TaxRate] BETWEEN 0 AND 100 AND [TotalAmount]>=0)
);
CREATE UNIQUE INDEX IX_ClientPackageRequests_OperationKey ON dbo.ClientPackageRequests(OperationKey);
CREATE UNIQUE INDEX IX_ClientPackageRequests_ClientId ON dbo.ClientPackageRequests(ClientId) WHERE [Status]=0;
CREATE INDEX IX_ClientPackageRequests_Status_CreatedOn ON dbo.ClientPackageRequests(Status,CreatedOn);
CREATE INDEX IX_ClientPackageRequests_RequestedByUserId ON dbo.ClientPackageRequests(RequestedByUserId);
CREATE INDEX IX_ClientPackageRequests_ReviewedByUserId ON dbo.ClientPackageRequests(ReviewedByUserId);
CREATE INDEX IX_ClientPackageRequests_PlanId ON dbo.ClientPackageRequests(PlanId);
CREATE INDEX IX_ClientPackageRequests_ClientSubscriptionId ON dbo.ClientPackageRequests(ClientSubscriptionId);
 INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261102140000_PackageUpgradeRequests',N'5.0.3');
END;
COMMIT;
