using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations { public partial class OrderPromotions : Migration { protected override void Up(MigrationBuilder migrationBuilder){migrationBuilder.Sql(@"SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
EXEC(N'ALTER TABLE dbo.ClientUserRoles ADD CanManagePromotions bit NOT NULL CONSTRAINT DF_ClientUserRoles_CanManagePromotions DEFAULT(0);');
EXEC(N'CREATE TABLE dbo.PromotionProducts(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PromotionProducts PRIMARY KEY,
 Name nvarchar(100) NOT NULL,NameEn nvarchar(100) NOT NULL,CreditCost int NOT NULL,DurationDays int NOT NULL,State bit NOT NULL,
 CONSTRAINT CK_PromotionProducts_Terms CHECK(CreditCost BETWEEN 1 AND 1000000 AND DurationDays BETWEEN 1 AND 90)
);');
EXEC(N'CREATE UNIQUE INDEX IX_PromotionProducts_Name ON dbo.PromotionProducts(Name);');
EXEC(N'CREATE UNIQUE INDEX IX_PromotionProducts_NameEn ON dbo.PromotionProducts(NameEn);');
EXEC(N'SET IDENTITY_INSERT dbo.PromotionProducts ON;
INSERT dbo.PromotionProducts(Id,Name,NameEn,CreditCost,DurationDays,State) VALUES(1,N''إعلان مميز — ٧ أيام'',N''Featured listing — 7 days'',1,7,1);
SET IDENTITY_INSERT dbo.PromotionProducts OFF;');
EXEC(N'CREATE TABLE dbo.OrderPromotions(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderPromotions PRIMARY KEY,
 OrderId int NULL,ClientId int NOT NULL,ClientSubscriptionId int NOT NULL,PromotionProductId int NOT NULL,CreditLedgerId int NOT NULL,
 OrderTitle nvarchar(max) NOT NULL,ProductName nvarchar(100) NOT NULL,ProductNameEn nvarchar(100) NOT NULL,
 CreditCost int NOT NULL,DurationDays int NOT NULL,StartsOn datetime2 NOT NULL,EndsOn datetime2 NOT NULL,AccessEndsOn datetime2 NOT NULL,
 CreatedByUserId int NOT NULL,StoppedOn datetime2 NULL,StoppedByUserId int NULL,OperationKey nvarchar(80) NOT NULL,
 CONSTRAINT CK_OrderPromotions_Terms CHECK(CreditCost BETWEEN 1 AND 1000000 AND DurationDays BETWEEN 1 AND 90 AND EndsOn>StartsOn),
 CONSTRAINT FK_OrderPromotions_Orders_OrderId FOREIGN KEY(OrderId) REFERENCES dbo.Orders(Id) ON DELETE SET NULL,
 CONSTRAINT FK_OrderPromotions_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(Id),
 CONSTRAINT FK_OrderPromotions_CLientFeatureSubscriptions_ClientSubscriptionId FOREIGN KEY(ClientSubscriptionId) REFERENCES dbo.CLientFeatureSubscriptions(ID),
 CONSTRAINT FK_OrderPromotions_PromotionProducts_PromotionProductId FOREIGN KEY(PromotionProductId) REFERENCES dbo.PromotionProducts(Id),
 CONSTRAINT FK_OrderPromotions_PromotionCreditLedgers_CreditLedgerId FOREIGN KEY(CreditLedgerId) REFERENCES dbo.PromotionCreditLedgers(Id),
 CONSTRAINT FK_OrderPromotions_AppUsers_CreatedByUserId FOREIGN KEY(CreatedByUserId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT FK_OrderPromotions_AppUsers_StoppedByUserId FOREIGN KEY(StoppedByUserId) REFERENCES dbo.AppUsers(Id)
);');
EXEC(N'CREATE UNIQUE INDEX IX_OrderPromotions_OperationKey ON dbo.OrderPromotions(OperationKey);');
EXEC(N'CREATE UNIQUE INDEX IX_OrderPromotions_CreditLedgerId ON dbo.OrderPromotions(CreditLedgerId);');
EXEC(N'CREATE INDEX IX_OrderPromotions_OrderId_EndsOn ON dbo.OrderPromotions(OrderId,EndsOn);');
EXEC(N'CREATE INDEX IX_OrderPromotions_ClientId_StartsOn ON dbo.OrderPromotions(ClientId,StartsOn);');
EXEC(N'CREATE INDEX IX_OrderPromotions_ClientSubscriptionId ON dbo.OrderPromotions(ClientSubscriptionId);');
EXEC(N'CREATE INDEX IX_OrderPromotions_PromotionProductId ON dbo.OrderPromotions(PromotionProductId);');
EXEC(N'CREATE INDEX IX_OrderPromotions_CreatedByUserId ON dbo.OrderPromotions(CreatedByUserId);');
EXEC(N'CREATE INDEX IX_OrderPromotions_StoppedByUserId ON dbo.OrderPromotions(StoppedByUserId);');
");} protected override void Down(MigrationBuilder migrationBuilder){migrationBuilder.Sql(@"DROP TABLE dbo.OrderPromotions;DROP TABLE dbo.PromotionProducts;ALTER TABLE dbo.ClientUserRoles DROP CONSTRAINT DF_ClientUserRoles_CanManagePromotions;ALTER TABLE dbo.ClientUserRoles DROP COLUMN CanManagePromotions;");}}}
