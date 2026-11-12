using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations { public partial class PackageSubscriptions : Migration { protected override void Up(MigrationBuilder migrationBuilder) {migrationBuilder.Sql(@"SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
EXEC(N'ALTER TABLE dbo.CLientFeatureSubscriptions ADD
 [IsManaged] bit NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_IsManaged DEFAULT(0),
 [IsActive] bit NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_IsActive DEFAULT(0),
 [IsFreePlan] bit NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_IsFreePlan DEFAULT(0),
 [StartDate] datetime2 NULL,
 [EndDate] datetime2 NULL,
 [BillingPeriodMonths] int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_BillingPeriodMonths DEFAULT(0),
 [PlanName] nvarchar(100) NULL,
 [PlanNameEn] nvarchar(100) NULL,
 [Currency] nvarchar(3) NULL,
 [BaseAmount] decimal(18,2) NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_BaseAmount DEFAULT(0),
 [TaxRate] decimal(18,2) NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_TaxRate DEFAULT(0),
 [TotalAmount] decimal(18,2) NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_TotalAmount DEFAULT(0),
 [ActiveListingLimit] int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_ActiveListingLimit DEFAULT(0),
 [ListingDurationDays] int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_ListingDurationDays DEFAULT(0),
 [MaxImages] int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_MaxImages DEFAULT(0),
 [TeamMembersLimit] int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_TeamMembersLimit DEFAULT(0),
 [MonthlyPromotionCredits] int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_MonthlyPromotionCredits DEFAULT(0),
 [CreatedByUserId] int NULL,
 [OperationKey] nvarchar(80) NULL;');
EXEC(N'ALTER TABLE dbo.CLientFeatureSubscriptions ADD CONSTRAINT CK_CLientFeatureSubscriptions_Managed CHECK([IsManaged]=0 OR ([StartDate] IS NOT NULL AND [PlanName] IS NOT NULL AND [PlanNameEn] IS NOT NULL AND [Currency] IS NOT NULL AND [BillingPeriodMonths] IN (1,3,12) AND (([IsFreePlan]=1 AND [EndDate] IS NULL) OR ([IsFreePlan]=0 AND [EndDate] IS NOT NULL AND [EndDate]>[StartDate])) AND [ActiveListingLimit]>=0 AND [ListingDurationDays]>=1 AND [MaxImages] BETWEEN 1 AND 40 AND [TeamMembersLimit]>=1 AND [MonthlyPromotionCredits]>=0 AND [BaseAmount]>=0 AND [TotalAmount]>=0 AND [TaxRate] BETWEEN 0 AND 100));');
EXEC(N'DROP INDEX IX_CLientFeatureSubscriptions_CLientID ON dbo.CLientFeatureSubscriptions;');
EXEC(N'CREATE UNIQUE INDEX IX_CLientFeatureSubscriptions_CLientID ON dbo.CLientFeatureSubscriptions(CLientID) WHERE IsManaged=1 AND IsActive=1;');
EXEC(N'CREATE UNIQUE INDEX IX_CLientFeatureSubscriptions_OperationKey ON dbo.CLientFeatureSubscriptions(OperationKey) WHERE OperationKey IS NOT NULL;');
EXEC(N'ALTER TABLE dbo.CLientFeatureSubscriptions ADD CONSTRAINT FK_CLientFeatureSubscriptions_AppUsers_CreatedByUserId FOREIGN KEY(CreatedByUserId) REFERENCES dbo.AppUsers(Id);');
EXEC(N'CREATE INDEX IX_CLientFeatureSubscriptions_CreatedByUserId ON dbo.CLientFeatureSubscriptions(CreatedByUserId);');
EXEC(N'CREATE TABLE dbo.PromotionCreditLedgers(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PromotionCreditLedgers PRIMARY KEY,
 ClientSubscriptionId int NOT NULL, ClientId int NOT NULL, PeriodStart datetime2 NOT NULL, ExpiresOn datetime2 NOT NULL,
 Delta int NOT NULL, ReasonCode nvarchar(40) NOT NULL, Note nvarchar(1000) NULL, OperationKey nvarchar(80) NOT NULL,
 CreatedByUserId int NULL, CreatedOn datetime2 NOT NULL,
 CONSTRAINT FK_PromotionCreditLedgers_CLientFeatureSubscriptions_ClientSubscriptionId FOREIGN KEY(ClientSubscriptionId) REFERENCES dbo.CLientFeatureSubscriptions(ID),
 CONSTRAINT FK_PromotionCreditLedgers_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(Id),
 CONSTRAINT FK_PromotionCreditLedgers_AppUsers_CreatedByUserId FOREIGN KEY(CreatedByUserId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT CK_PromotionCreditLedgers_Period CHECK(ExpiresOn>PeriodStart AND Delta<>0)
);');
EXEC(N'CREATE UNIQUE INDEX IX_PromotionCreditLedgers_OperationKey ON dbo.PromotionCreditLedgers(OperationKey);');
EXEC(N'CREATE INDEX IX_PromotionCreditLedgers_ClientSubscriptionId_PeriodStart ON dbo.PromotionCreditLedgers(ClientSubscriptionId,PeriodStart);');
EXEC(N'CREATE INDEX IX_PromotionCreditLedgers_ClientId ON dbo.PromotionCreditLedgers(ClientId);');
EXEC(N'CREATE INDEX IX_PromotionCreditLedgers_CreatedByUserId ON dbo.PromotionCreditLedgers(CreatedByUserId);');
");} protected override void Down(MigrationBuilder migrationBuilder) {migrationBuilder.Sql(@"DROP TABLE dbo.PromotionCreditLedgers;
DROP INDEX IX_CLientFeatureSubscriptions_CLientID ON dbo.CLientFeatureSubscriptions;
DROP INDEX IX_CLientFeatureSubscriptions_OperationKey ON dbo.CLientFeatureSubscriptions;
DROP INDEX IX_CLientFeatureSubscriptions_CreatedByUserId ON dbo.CLientFeatureSubscriptions;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT CK_CLientFeatureSubscriptions_Managed,FK_CLientFeatureSubscriptions_AppUsers_CreatedByUserId;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_IsManaged;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_IsActive;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_IsFreePlan;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_BillingPeriodMonths;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_BaseAmount;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_TaxRate;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_TotalAmount;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_ActiveListingLimit;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_ListingDurationDays;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_MaxImages;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_TeamMembersLimit;
ALTER TABLE dbo.CLientFeatureSubscriptions DROP CONSTRAINT DF_CLientFeatureSubscriptions_MonthlyPromotionCredits;
CREATE INDEX IX_CLientFeatureSubscriptions_CLientID ON dbo.CLientFeatureSubscriptions(CLientID);
ALTER TABLE dbo.CLientFeatureSubscriptions DROP COLUMN [IsManaged],[IsActive],[IsFreePlan],[StartDate],[EndDate],[BillingPeriodMonths],[PlanName],[PlanNameEn],[Currency],[BaseAmount],[TaxRate],[TotalAmount],[ActiveListingLimit],[ListingDurationDays],[MaxImages],[TeamMembersLimit],[MonthlyPromotionCredits],[CreatedByUserId],[OperationKey];");}}}
