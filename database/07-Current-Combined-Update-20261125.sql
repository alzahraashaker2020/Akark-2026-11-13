-- Better Future full database update — 25 November 2026
-- Run in SSMS against the existing website database BEFORE replacing the application.
-- No accounts, listings, images or subscription snapshots are deleted or reset.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
IF OBJECT_ID(N'dbo.__EFMigrationsHistory',N'U') IS NULL THROW 51000,'Select the existing website database.',1;
GO
-- ClientTypeFreePlan.sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.ClientTypes',N'U') IS NULL
 THROW 51000, 'ClientTypes table missing. Select the existing website database.', 1;
IF COL_LENGTH(N'dbo.ClientTypes',N'AllowFreePlan') IS NULL
 ALTER TABLE dbo.ClientTypes ADD AllowFreePlan bit NOT NULL CONSTRAINT DF_ClientTypes_AllowFreePlan DEFAULT(1);
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261125090000_ClientTypeFreePlan')
 INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261125090000_ClientTypeFreePlan',N'10.0.14');
COMMIT;
-- Existing active subscriptions and user states are intentionally unchanged.
-- Disable free eligibility for chosen types using the merchant types administration screen.
GO
-- ListingViews.sql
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
GO
-- AdvertisingCatalog.sql
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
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
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261125160000_AdvertisingCatalog') INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261125160000_AdvertisingCatalog',N'10.0.14');
COMMIT;
GO
-- CommercialEntitlements.sql
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.FetureSubscriptions','ProjectLimit') IS NULL ALTER TABLE dbo.FetureSubscriptions ADD ProjectLimit int NOT NULL CONSTRAINT DF_FetureSubscriptions_ProjectLimit DEFAULT(0);
IF COL_LENGTH('dbo.FetureSubscriptions','MonthlyHomepageCredits') IS NULL ALTER TABLE dbo.FetureSubscriptions ADD MonthlyHomepageCredits int NOT NULL CONSTRAINT DF_FetureSubscriptions_HomeCredits DEFAULT(0);
IF COL_LENGTH('dbo.CLientFeatureSubscriptions','ProjectLimit') IS NULL ALTER TABLE dbo.CLientFeatureSubscriptions ADD ProjectLimit int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_ProjectLimit DEFAULT(0);
IF COL_LENGTH('dbo.CLientFeatureSubscriptions','MonthlyHomepageCredits') IS NULL ALTER TABLE dbo.CLientFeatureSubscriptions ADD MonthlyHomepageCredits int NOT NULL CONSTRAINT DF_CLientFeatureSubscriptions_HomeCredits DEFAULT(0);
IF COL_LENGTH('dbo.Clients','AccountManagerUserId') IS NULL ALTER TABLE dbo.Clients ADD AccountManagerUserId int NULL;
IF OBJECT_ID('dbo.ProjectUnits','U') IS NULL BEGIN
 CREATE TABLE dbo.ProjectUnits(Id int IDENTITY PRIMARY KEY,AdvertisingRequestId int NOT NULL,OrderId int NOT NULL);
 CREATE UNIQUE INDEX IX_ProjectUnits_AdvertisingRequestId_OrderId ON dbo.ProjectUnits(AdvertisingRequestId,OrderId);
END;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261125170000_CommercialEntitlements') INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261125170000_CommercialEntitlements',N'10.0.14');
COMMIT;
GO
-- PaidPlans.sql
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @paid int=(SELECT TOP(1) Id FROM dbo.Subscriptiontypes ORDER BY CASE WHEN Id=2 THEN 0 ELSE 1 END,Id);
IF @paid IS NULL THROW 51000,'Subscription classifications are missing.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.FetureSubscriptions WHERE NameEn=N'Individual Owner') INSERT dbo.FetureSubscriptions(Name,NameEn,Id_Subscriptiontype,Value,Description,DescriptionEn,IsConfigured,State,IsDefaultFree,ActiveListingLimit,ListingDurationDays,MaxImages,TeamMembersLimit,MonthlyPromotionCredits,MonthlyPrice,QuarterlyPrice,AnnualPrice,TaxRate,Currency) VALUES(N'باقة المالك الفردي',N'Individual Owner',@paid,499,N'حتى 5 عقارات نشطة، 15 صورة، 30 يومًا للإعلان، استقبال طلبات التواصل، ورصيد تمييز واحد شهريًا.',N'5 active listings, 15 images, 30-day listing duration, contact enquiries and 1 monthly promotion credit.',1,1,0,5,30,15,1,1,499,1497,5089.80,0,N'EGP');
IF NOT EXISTS(SELECT 1 FROM dbo.FetureSubscriptions WHERE NameEn=N'Broker Pro') INSERT dbo.FetureSubscriptions(Name,NameEn,Id_Subscriptiontype,Value,Description,DescriptionEn,IsConfigured,State,IsDefaultFree,ActiveListingLimit,ListingDurationDays,MaxImages,TeamMembersLimit,MonthlyPromotionCredits,MonthlyPrice,QuarterlyPrice,AnnualPrice,TaxRate,Currency) VALUES(N'باقة الوسيط Pro',N'Broker Pro',@paid,1490,N'حتى 25 عقارًا نشطًا، 25 صورة للعقار، 3 أرصدة تمييز شهريًا، اتصال وواتساب وإحصاءات المشاهدات.',N'25 active listings, 25 images, 3 monthly promotion credits, phone/WhatsApp and view statistics.',1,1,0,25,30,25,1,3,1490,4470,15198.00,0,N'EGP');
IF NOT EXISTS(SELECT 1 FROM dbo.FetureSubscriptions WHERE NameEn=N'Business Office') INSERT dbo.FetureSubscriptions(Name,NameEn,Id_Subscriptiontype,Value,Description,DescriptionEn,IsConfigured,State,IsDefaultFree,ActiveListingLimit,ListingDurationDays,MaxImages,TeamMembersLimit,MonthlyPromotionCredits,MonthlyPrice,QuarterlyPrice,AnnualPrice,TaxRate,Currency) VALUES(N'باقة المكتب Business',N'Business Office',@paid,3990,N'حتى 100 عقار نشط، 35 صورة، 10 أرصدة تمييز شهريًا، حتى 5 مستخدمين للحساب، متابعة طلبات العملاء وتقارير المشاهدات.',N'100 active listings, 35 images, 10 monthly credits, up to 5 account users, enquiry tracking and view reports.',1,1,0,100,30,35,5,10,3990,11970,40698.00,0,N'EGP');
IF NOT EXISTS(SELECT 1 FROM dbo.FetureSubscriptions WHERE NameEn=N'Developer') INSERT dbo.FetureSubscriptions(Name,NameEn,Id_Subscriptiontype,Value,Description,DescriptionEn,IsConfigured,State,IsDefaultFree,ActiveListingLimit,ListingDurationDays,MaxImages,TeamMembersLimit,MonthlyPromotionCredits,MonthlyPrice,QuarterlyPrice,AnnualPrice,TaxRate,Currency) VALUES(N'باقة المطور Developer',N'Developer',@paid,9900,N'حتى 300 وحدة نشطة، 6 صور لكل وحدة، 3 مستخدمين. خدمات صفحات المشروعات والحملات تحجز من شاشة التمييز والإعلانات.',N'300 active units, 6 images per unit and 3 users. Project pages and campaigns are booked through advertising services.',1,1,0,300,30,6,3,0,9900,29700,100980.00,0,N'EGP');
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261125180000_PaidPlanCatalog')
BEGIN
 UPDATE dbo.FetureSubscriptions SET ProjectLimit=10,MonthlyHomepageCredits=2,
 Description=N'حتى 300 وحدة نشطة أو 10 صفحات مشروعات. 6 صور لكل وحدة، 3 مستخدمين، وظهوران بالرئيسية شهريًا. دعم وإدارة حساب من الإدارة، وربط جماعي للوحدات بالمشروعات.',
 DescriptionEn=N'300 active units or 10 project pages, 6 images per unit, 3 users, 2 monthly homepage placements, administration-managed account support and bulk linking of units.' WHERE NameEn=N'Developer';
 UPDATE dbo.FetureSubscriptions SET State=0 WHERE IsConfigured=1 AND IsDefaultFree=0 AND NameEn NOT IN(N'Individual Owner',N'Broker Pro',N'Business Office',N'Developer');
 INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261125180000_PaidPlanCatalog',N'10.0.14');
END;
COMMIT;
GO

GO
-- Run against the existing commercial release database in SSMS. Safe to repeat.
BEGIN TRANSACTION;
SET QUOTED_IDENTIFIER ON;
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

IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261125230000_AdvertisingTargets') INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261125230000_AdvertisingTargets',N'10.0.14');
COMMIT;
