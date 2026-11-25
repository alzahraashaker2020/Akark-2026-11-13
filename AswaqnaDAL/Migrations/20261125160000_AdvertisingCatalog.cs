using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations {
[DbContext(typeof(AswaknaContext)),Migration("20261125160000_AdvertisingCatalog")]
public class AdvertisingCatalogMigration:Migration {
protected override void Up(MigrationBuilder m){m.Sql(@"SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.AdvertisingServices',N'U') IS NULL
 CREATE TABLE dbo.AdvertisingServices(Id int IDENTITY PRIMARY KEY,Name nvarchar(100) NOT NULL,NameEn nvarchar(100) NOT NULL,Description nvarchar(1000) NOT NULL,DescriptionEn nvarchar(1000) NOT NULL,Kind nvarchar(20) NOT NULL,Price decimal(18,2) NOT NULL,DurationDays int NOT NULL,State bit NOT NULL,CONSTRAINT CK_AdvertisingServices_Terms CHECK(Price>=0 AND DurationDays BETWEEN 1 AND 365));
IF OBJECT_ID(N'dbo.AdvertisingRequests',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.AdvertisingRequests(Id int IDENTITY PRIMARY KEY,ClientId int NOT NULL,RequestedByUserId int NOT NULL,ServiceId int NOT NULL,OrderId int NULL,AreaId int NULL,ServiceName nvarchar(100) NOT NULL,ServiceNameEn nvarchar(100) NOT NULL,Kind nvarchar(20) NOT NULL,Price decimal(18,2) NOT NULL,DurationDays int NOT NULL,StartsOn datetime2 NOT NULL,EndsOn datetime2 NOT NULL,CreatedOn datetime2 NOT NULL,Status int NOT NULL,Brief nvarchar(2000) NULL,ReviewNote nvarchar(1000) NULL,ReviewedByUserId int NULL,ReviewedOn datetime2 NULL,LastRenewedOn datetime2 NULL,ImageName nvarchar(100) NULL,RowVersion rowversion NOT NULL,
 CONSTRAINT CK_AdvertisingRequests_Status CHECK(Status BETWEEN 0 AND 3),CONSTRAINT CK_AdvertisingRequests_Terms CHECK(Price>=0 AND EndsOn>StartsOn));
 CREATE INDEX IX_AdvertisingRequests_Status_StartsOn_EndsOn ON dbo.AdvertisingRequests(Status,StartsOn,EndsOn);
 CREATE INDEX IX_AdvertisingRequests_ClientId ON dbo.AdvertisingRequests(ClientId);
END;
IF COL_LENGTH('dbo.AdvertisingRequests','ActivatedByUserId') IS NULL ALTER TABLE dbo.AdvertisingRequests ADD ActivatedByUserId int NULL;
IF COL_LENGTH('dbo.AdvertisingRequests','ActivatedOn') IS NULL ALTER TABLE dbo.AdvertisingRequests ADD ActivatedOn datetime2 NULL;
IF COL_LENGTH('dbo.AdvertisingRequests','PaymentReference') IS NULL ALTER TABLE dbo.AdvertisingRequests ADD PaymentReference nvarchar(1000) NULL;
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'feature') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'إعلان مميز',N'Featured listing',N'شارة ممول وإظهار الإعلان داخل المواضع الممولة.',N'Sponsored badge and separate sponsored listing slots.',N'feature',199,7,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'top') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'أولوية نتائج البحث',N'Top Search',N'ظهور ممول داخل نتائج البحث المطابقة للفلاتر.',N'Sponsored placement in matching search results.',N'top',349,7,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'area') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'أولوية المنطقة',N'Area Spotlight',N'موضع ممول داخل نتائج المنطقة المطابقة.',N'Sponsored placement in the matching area.',N'area',599,7,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'home') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'ظهور بالرئيسية',N'Homepage Spotlight',N'إعلان داخل مواضع الصفحة الرئيسية حسب توافر الحجز.',N'Listing in reserved homepage placement.',N'home',990,7,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'repost') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'إعادة نشر تلقائي',N'Automatic republishing',N'إعادة نشر يومية أثناء مدة الخدمة بشرط صلاحية الحساب والباقة والإعلان.',N'Daily republishing during the service while the account, package and listing remain eligible.',N'repost',99,30,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'bannerhome') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'بانر الرئيسية',N'Homepage banner',N'مساحة إعلانية بالصورة ومراجعة الإدارة.',N'Reviewed image advertising space.',N'bannerhome',12000,7,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'bannerarea') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'بانر منطقة أو مشروع',N'Area / project banner',N'حملة مخصصة حسب المنطقة المختارة ومراجعة الإدارة.',N'Location-targeted campaign reviewed by administration.',N'bannerarea',4500,7,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'project') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'مشروع تحت الضوء',N'Project Spotlight',N'صفحة مشروع مميزة وربط الوحدات المنشورة بها.',N'Featured project page linked to published units.',N'project',18000,30,1);
IF NOT EXISTS(SELECT 1 FROM dbo.AdvertisingServices WHERE Kind=N'campaign') INSERT dbo.AdvertisingServices(Name,NameEn,Description,DescriptionEn,Kind,Price,DurationDays,State) VALUES(N'حملة Email أو Push',N'Email / Push campaign',N'طلب تنفيذ حملة عبر الإدارة بعد الاتفاق على الجمهور وخدمة الإرسال.',N'Administration-managed delivery after agreeing audience and sending service.',N'campaign',3000,1,1);
");}
protected override void Down(MigrationBuilder m){m.DropTable("AdvertisingRequests");m.DropTable("AdvertisingServices");}
}}
