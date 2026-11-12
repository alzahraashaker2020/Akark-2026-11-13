-- CURRENT MODEL BASELINE. EMPTY DATABASE ONLY. No user/business records included.
SET NOCOUNT ON; SET XACT_ABORT ON; SET QUOTED_IDENTIFIER ON;
IF @@TRANCOUNT<>0 THROW 51000,'Open a fresh query connection.',1;
IF EXISTS(SELECT 1 FROM sys.tables WHERE is_ms_shipped=0) THROW 51000,'Use a new empty database; existing database must use incremental migrations.',1;
BEGIN TRY
 BEGIN TRANSACTION;
 EXEC(N'CREATE TABLE [AdvCategory] (
    [ID] int NOT NULL IDENTITY,
    [type] nvarchar(max) NULL,
    CONSTRAINT [PK_AdvCategory] PRIMARY KEY ([ID])
);
');
 EXEC(N'
CREATE TABLE [ClientTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [State] bit NOT NULL,
    CONSTRAINT [PK_ClientTypes] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientTypes_Name] CHECK (LEN(LTRIM(RTRIM([Name]))) > 0),
    CONSTRAINT [CK_ClientTypes_NameEn] CHECK (LEN(LTRIM(RTRIM([NameEn]))) > 0)
);
');
 EXEC(N'
CREATE TABLE [ClientUserRoles] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [State] bit NOT NULL,
    [CanManageUsers] bit NOT NULL,
    [CanManageOrders] bit NOT NULL,
    [CanManageDocuments] bit NOT NULL,
    [CanManagePromotions] bit NOT NULL DEFAULT CAST(0 AS bit),
    [CanManageInterests] bit NOT NULL DEFAULT CAST(0 AS bit),
    CONSTRAINT [PK_ClientUserRoles] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientUserRoles_Name] CHECK (LEN(LTRIM(RTRIM([Name]))) > 0),
    CONSTRAINT [CK_ClientUserRoles_NameEn] CHECK (LEN(LTRIM(RTRIM([NameEn]))) > 0)
);
');
 EXEC(N'
CREATE TABLE [Countres] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Countres] PRIMARY KEY ([Id])
);
');
 EXEC(N'
CREATE TABLE [DocumentTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [State] bit NOT NULL,
    CONSTRAINT [PK_DocumentTypes] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_DocumentTypes_Name] CHECK (LEN(LTRIM(RTRIM([Name]))) > 0),
    CONSTRAINT [CK_DocumentTypes_NameEn] CHECK (LEN(LTRIM(RTRIM([NameEn]))) > 0)
);
');
 EXEC(N'
CREATE TABLE [Features] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(50) NOT NULL,
    [subscr_type] nvarchar(50) NOT NULL,
    [subscr_price] float NOT NULL,
    CONSTRAINT [PK_Features] PRIMARY KEY ([id])
);
');
 EXEC(N'
CREATE TABLE [Fields] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(50) NOT NULL,
    [caption] nvarchar(50) NOT NULL,
    [type] nvarchar(50) NOT NULL,
    [toolAdd] nvarchar(50) NOT NULL,
    [toolEdit] nvarchar(50) NOT NULL,
    [toolView] nvarchar(50) NOT NULL,
    [maxLength] int NULL,
    [minValue] int NULL,
    [maxValue] float NULL,
    [state] bit NOT NULL,
    CONSTRAINT [PK_Fields] PRIMARY KEY ([id])
);
');
 EXEC(N'
CREATE TABLE [Industries] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(100) NOT NULL,
    [desc] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Industries] PRIMARY KEY ([id])
);
');
 EXEC(N'
CREATE TABLE [Privialge] (
    [ID] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NULL,
    CONSTRAINT [PK_Privialge] PRIMARY KEY ([ID])
);
');
 EXEC(N'
CREATE TABLE [PromotionProducts] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [CreditCost] int NOT NULL,
    [DurationDays] int NOT NULL,
    [State] bit NOT NULL,
    CONSTRAINT [PK_PromotionProducts] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_PromotionProducts_Terms] CHECK ([CreditCost] BETWEEN 1 AND 1000000 AND [DurationDays] BETWEEN 1 AND 90)
);
');
 EXEC(N'
CREATE TABLE [Role] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY ([Id])
);
');
 EXEC(N'
CREATE TABLE [SiteContactSettings] (
    [Id] int NOT NULL,
    [Email] nvarchar(200) NULL,
    [WhatsAppNumber] nvarchar(32) NULL,
    [FacebookUrl] nvarchar(1000) NULL,
    [InstagramUrl] nvarchar(1000) NULL,
    [TikTokUrl] nvarchar(1000) NULL,
    [YouTubeUrl] nvarchar(1000) NULL,
    [LinkedInUrl] nvarchar(1000) NULL,
    [XUrl] nvarchar(1000) NULL,
    [State] bit NOT NULL,
    [RowVersion] rowversion NOT NULL,
    [UpdatedOn] datetime2 NOT NULL,
    [UpdatedByUserId] int NULL,
    CONSTRAINT [PK_SiteContactSettings] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_SiteContactSettings_Singleton] CHECK ([Id] = 1)
);
');
 EXEC(N'
CREATE TABLE [Subscriptions] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id])
);
');
 EXEC(N'
CREATE TABLE [TypeOfOrders] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TypeOfOrders] PRIMARY KEY ([Id])
);
');
 EXEC(N'
CREATE TABLE [Advertisment] (
    [ID] int NOT NULL IDENTITY,
    [Header] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [PostedON] datetime2 NOT NULL,
    [RemovedON] datetime2 NOT NULL,
    [CategoryID] int NOT NULL,
    CONSTRAINT [PK_Advertisment] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Advertisment_AdvCategory_CategoryID] FOREIGN KEY ([CategoryID]) REFERENCES [AdvCategory] ([ID]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Governorates] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [CountryID] int NOT NULL,
    CONSTRAINT [PK_Governorates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Governorates_Countres_CountryID] FOREIGN KEY ([CountryID]) REFERENCES [Countres] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [ClientTypeDocuments] (
    [Id] int NOT NULL IDENTITY,
    [ClientTypeId] int NOT NULL,
    [DocumentTypeId] int NOT NULL,
    [IsRequired] bit NOT NULL,
    [MinFiles] int NOT NULL,
    [MaxFiles] int NOT NULL,
    [MaxFileSizeMB] int NOT NULL,
    [AllowImages] bit NOT NULL,
    [AllowPdf] bit NOT NULL,
    [RequireExpiryDate] bit NOT NULL,
    [State] bit NOT NULL,
    CONSTRAINT [PK_ClientTypeDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientTypeDocuments_Files] CHECK ([MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50),
    CONSTRAINT [CK_ClientTypeDocuments_Formats] CHECK ([AllowImages] = 1 OR [AllowPdf] = 1),
    CONSTRAINT [CK_ClientTypeDocuments_Size] CHECK ([MaxFileSizeMB] >= 1 AND [MaxFileSizeMB] <= 25),
    CONSTRAINT [FK_ClientTypeDocuments_ClientTypes_ClientTypeId] FOREIGN KEY ([ClientTypeId]) REFERENCES [ClientTypes] ([Id]),
    CONSTRAINT [FK_ClientTypeDocuments_DocumentTypes_DocumentTypeId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [DocumentTypes] ([Id])
);
');
 EXEC(N'
CREATE TABLE [Categories] (
    [id] int NOT NULL IDENTITY,
    [name] nvarchar(100) NOT NULL,
    [industryID] int NOT NULL,
    [image] nvarchar(150) NULL,
    [state] bit NOT NULL,
    [desc] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([id]),
    CONSTRAINT [FK_Categories_IndustryFields] FOREIGN KEY ([industryID]) REFERENCES [Industries] ([id])
);
');
 EXEC(N'
CREATE TABLE [AppUsers] (
    [id] int NOT NULL IDENTITY,
    [userName] nvarchar(50) NOT NULL,
    [realName] nvarchar(max) NULL,
    [email] nvarchar(100) NOT NULL,
    [phone] nvarchar(50) NOT NULL,
    [address] nvarchar(100) NULL,
    [password] nvarchar(50) NOT NULL,
    [confirmPassword] nvarchar(50) NULL,
    [SecurityStamp] nvarchar(64) NOT NULL DEFAULT (CONVERT(nvarchar(36), NEWID())),
    [PasswordHash] nvarchar(500) NULL,
    [image] nvarchar(150) NULL,
    [img_byte] image NULL,
    [state] bit NULL,
    [note] nvarchar(max) NULL,
    [NormalizedPhone] nvarchar(16) NULL,
    [PhoneLoginKey] nvarchar(32) NULL,
    [IsPrimaryAdmin] bit NOT NULL DEFAULT CAST(0 AS bit),
    [AdminPermissions] nvarchar(4000) NULL,
    [roleID] int NULL,
    [subscr_date] date NULL,
    CONSTRAINT [PK_AppUsers] PRIMARY KEY ([id]),
    CONSTRAINT [FK_Users_Role] FOREIGN KEY ([roleID]) REFERENCES [Role] ([Id])
);
');
 EXEC(N'
CREATE TABLE [RolePrivilage] (
    [ID] int NOT NULL IDENTITY,
    [RoleID] int NOT NULL,
    [PrivilageID] int NOT NULL,
    CONSTRAINT [PK_RolePrivilage] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_RolePrivilage_Privialge_PrivilageID] FOREIGN KEY ([PrivilageID]) REFERENCES [Privialge] ([ID]) ON DELETE CASCADE,
    CONSTRAINT [FK_RolePrivilage_Role_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [Role] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Subscriptiontypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [SubscriptionId] int NOT NULL,
    CONSTRAINT [PK_Subscriptiontypes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Subscriptiontypes_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [Subscriptions] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [AdvImage] (
    [ID] int NOT NULL IDENTITY,
    [Image] nvarchar(max) NULL,
    [AdvertismentID] int NOT NULL,
    CONSTRAINT [PK_AdvImage] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_AdvImage_Advertisment_AdvertismentID] FOREIGN KEY ([AdvertismentID]) REFERENCES [Advertisment] ([ID]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Cites] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [GovernmentId] int NOT NULL,
    CONSTRAINT [PK_Cites] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Cites_Governorates_GovernmentId] FOREIGN KEY ([GovernmentId]) REFERENCES [Governorates] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [IndustryCategories] (
    [id] int NOT NULL IDENTITY,
    [industryID] int NOT NULL,
    [categoryID] int NULL,
    [state] bit NULL,
    [desc] nvarchar(max) NULL,
    CONSTRAINT [PK_IndustryCategories] PRIMARY KEY ([id]),
    CONSTRAINT [FK_IndustryCategories_Categories] FOREIGN KEY ([categoryID]) REFERENCES [Categories] ([id]),
    CONSTRAINT [FK_IndustryCategories_IndustryFields] FOREIGN KEY ([industryID]) REFERENCES [Industries] ([id])
);
');
 EXEC(N'
CREATE TABLE [ProductsOrServices] (
    [id] int NOT NULL,
    [Name] nvarchar(50) NOT NULL,
    [categoryID] int NOT NULL,
    [image] nvarchar(150) NULL,
    [img_byte] int NULL,
    [state] bit NOT NULL,
    [desc] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ProductsOrServices] PRIMARY KEY ([id]),
    CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([categoryID]) REFERENCES [Categories] ([id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Clients] (
    [id] int NOT NULL IDENTITY,
    [industryID] int NOT NULL,
    [delete_state] bit NOT NULL,
    [userID] int NULL,
    [ClientTypeId] int NULL,
    [subscr_date] date NULL,
    [subscr_type_by_months] int NULL,
    [renew_date] date NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY ([id]),
    CONSTRAINT [FK_Clients_ClientTypes_ClientTypeId] FOREIGN KEY ([ClientTypeId]) REFERENCES [ClientTypes] ([Id]),
    CONSTRAINT [FK_Clients_IndustryFields] FOREIGN KEY ([industryID]) REFERENCES [Industries] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Clients_Users] FOREIGN KEY ([userID]) REFERENCES [AppUsers] ([id])
);
');
 EXEC(N'
CREATE TABLE [Requests] (
    [id] int NOT NULL,
    [userID] int NULL,
    [desc] nvarchar(max) NULL,
    [Message] nvarchar(max) NULL,
    [date] date NULL,
    [State] nvarchar(50) NULL,
    CONSTRAINT [PK_Requests] PRIMARY KEY ([id]),
    CONSTRAINT [FK_Requests_Users] FOREIGN KEY ([userID]) REFERENCES [AppUsers] ([id])
);
');
 EXEC(N'
CREATE TABLE [FetureSubscriptions] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Id_Subscriptiontype] int NOT NULL,
    [Value] float NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [NameEn] nvarchar(100) NULL,
    [DescriptionEn] nvarchar(2000) NULL,
    [IsConfigured] bit NOT NULL DEFAULT CAST(0 AS bit),
    [State] bit NOT NULL DEFAULT CAST(1 AS bit),
    [IsDefaultFree] bit NOT NULL DEFAULT CAST(0 AS bit),
    [ActiveListingLimit] int NOT NULL DEFAULT 0,
    [ListingDurationDays] int NOT NULL DEFAULT 30,
    [MaxImages] int NOT NULL DEFAULT 8,
    [TeamMembersLimit] int NOT NULL DEFAULT 1,
    [MonthlyPromotionCredits] int NOT NULL DEFAULT 0,
    [MonthlyPrice] decimal(18,2) NOT NULL DEFAULT 0.0,
    [QuarterlyPrice] decimal(18,2) NOT NULL DEFAULT 0.0,
    [AnnualPrice] decimal(18,2) NOT NULL DEFAULT 0.0,
    [TaxRate] decimal(18,2) NOT NULL DEFAULT 0.0,
    [Currency] nvarchar(3) NULL,
    CONSTRAINT [PK_FetureSubscriptions] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_FetureSubscriptions_Configured] CHECK ([IsConfigured]=0 OR ([NameEn] IS NOT NULL AND LEN(LTRIM(RTRIM([NameEn]))) BETWEEN 1 AND 100 AND [DescriptionEn] IS NOT NULL AND LEN(LTRIM(RTRIM([DescriptionEn]))) BETWEEN 1 AND 2000 AND LEN(LTRIM(RTRIM([Name]))) BETWEEN 1 AND 100 AND LEN(LTRIM(RTRIM([Description]))) BETWEEN 1 AND 2000 AND [Currency] IS NOT NULL AND DATALENGTH([Currency])=6 AND [Currency] COLLATE Latin1_General_100_BIN2 NOT LIKE ''%[^A-Z]%'')),
    CONSTRAINT [CK_FetureSubscriptions_Free] CHECK ([IsDefaultFree]=0 OR ([IsConfigured]=1 AND [State]=1 AND [MonthlyPrice]=0 AND [QuarterlyPrice]=0 AND [AnnualPrice]=0 AND [MonthlyPromotionCredits]=0)),
    CONSTRAINT [CK_FetureSubscriptions_Limits] CHECK ([ActiveListingLimit] BETWEEN 0 AND 100000 AND [ListingDurationDays] BETWEEN 1 AND 3650 AND [MaxImages] BETWEEN 1 AND 40 AND [TeamMembersLimit] BETWEEN 1 AND 1000 AND [MonthlyPromotionCredits] BETWEEN 0 AND 1000000),
    CONSTRAINT [CK_FetureSubscriptions_Prices] CHECK ([MonthlyPrice] BETWEEN 0 AND 1000000000 AND [QuarterlyPrice] BETWEEN 0 AND 1000000000 AND [AnnualPrice] BETWEEN 0 AND 1000000000 AND [TaxRate] BETWEEN 0 AND 100),
    CONSTRAINT [FK_FetureSubscriptions_Subscriptiontypes_Id_Subscriptiontype] FOREIGN KEY ([Id_Subscriptiontype]) REFERENCES [Subscriptiontypes] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Areaes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [CityId] int NOT NULL,
    CONSTRAINT [PK_Areaes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Areaes_Cites_CityId] FOREIGN KEY ([CityId]) REFERENCES [Cites] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [ProductFields] (
    [id] int NOT NULL IDENTITY,
    [ProdOrServID] int NOT NULL,
    [fieldID] int NOT NULL,
    CONSTRAINT [PK_ProductFields] PRIMARY KEY ([id]),
    CONSTRAINT [FK_ProductFields_Fields] FOREIGN KEY ([fieldID]) REFERENCES [Fields] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProductFields_Products] FOREIGN KEY ([ProdOrServID]) REFERENCES [ProductsOrServices] ([id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [ClientDocuments] (
    [Id] int NOT NULL IDENTITY,
    [ClientId] int NOT NULL,
    [ClientTypeDocumentId] int NOT NULL,
    [SubmittedByUserId] int NOT NULL,
    [SubmittedOn] datetime2 NOT NULL,
    [ExpiryDate] date NULL,
    [Version] int NOT NULL,
    [Status] int NOT NULL,
    [ReviewedByUserId] int NULL,
    [ReviewedOn] datetime2 NULL,
    [ReviewNote] nvarchar(1000) NULL,
    [MinFiles] int NOT NULL,
    [MaxFiles] int NOT NULL,
    [MaxFileSizeMB] int NOT NULL,
    [AllowImages] bit NOT NULL,
    [AllowPdf] bit NOT NULL,
    [RequireExpiryDate] bit NOT NULL,
    [RowVersion] rowversion NULL,
    CONSTRAINT [PK_ClientDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientDocuments_Files] CHECK ([MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50),
    CONSTRAINT [CK_ClientDocuments_Formats] CHECK ([AllowImages] = 1 OR [AllowPdf] = 1),
    CONSTRAINT [CK_ClientDocuments_Review] CHECK (([Status] = 0 AND [ReviewedByUserId] IS NULL AND [ReviewedOn] IS NULL) OR ([Status] IN (1,2) AND [ReviewedByUserId] IS NOT NULL AND [ReviewedOn] IS NOT NULL AND ([Status] = 1 OR ([ReviewNote] IS NOT NULL AND LEN(LTRIM(RTRIM([ReviewNote]))) > 0)))),
    CONSTRAINT [CK_ClientDocuments_Size] CHECK ([MaxFileSizeMB] BETWEEN 1 AND 25),
    CONSTRAINT [CK_ClientDocuments_Status] CHECK ([Status] IN (0,1,2)),
    CONSTRAINT [CK_ClientDocuments_Version] CHECK ([Version] >= 1),
    CONSTRAINT [FK_ClientDocuments_AppUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientDocuments_AppUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientDocuments_ClientTypeDocuments_ClientTypeDocumentId] FOREIGN KEY ([ClientTypeDocumentId]) REFERENCES [ClientTypeDocuments] ([Id]),
    CONSTRAINT [FK_ClientDocuments_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id])
);
');
 EXEC(N'
CREATE TABLE [ClientUsers] (
    [Id] int NOT NULL IDENTITY,
    [ClientId] int NOT NULL,
    [UserId] int NOT NULL,
    [ClientUserRoleId] int NOT NULL,
    [NormalizedUserName] nvarchar(50) NOT NULL,
    [State] bit NOT NULL,
    [SessionVersion] int NOT NULL,
    [CreatedByUserId] int NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [UpdatedByUserId] int NULL,
    [UpdatedOn] datetime2 NULL,
    [RowVersion] rowversion NULL,
    CONSTRAINT [PK_ClientUsers] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientUsers_NormalizedUserName] CHECK (LEN(LTRIM(RTRIM([NormalizedUserName]))) BETWEEN 3 AND 50),
    CONSTRAINT [CK_ClientUsers_SessionVersion] CHECK ([SessionVersion] >= 1),
    CONSTRAINT [FK_ClientUsers_AppUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientUsers_AppUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientUsers_AppUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientUsers_ClientUserRoles_ClientUserRoleId] FOREIGN KEY ([ClientUserRoleId]) REFERENCES [ClientUserRoles] ([Id]),
    CONSTRAINT [FK_ClientUsers_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id])
);
');
 EXEC(N'
CREATE TABLE [FeaturesClients] (
    [id] int NOT NULL IDENTITY,
    [feature_id] int NOT NULL,
    [client_id] int NOT NULL,
    [subscr_period] int NOT NULL,
    [subscr_date] date NOT NULL,
    [renew_date] date NULL,
    [subscr_value] float NULL,
    [status] bit NULL,
    CONSTRAINT [PK_FeaturesClients] PRIMARY KEY ([id]),
    CONSTRAINT [FK_FeaturesClients_Clients] FOREIGN KEY ([client_id]) REFERENCES [Clients] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_FeaturesClients_Features] FOREIGN KEY ([feature_id]) REFERENCES [Features] ([id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Offers] (
    [id] int NOT NULL IDENTITY,
    [prodOrServId] int NOT NULL,
    [clientId] int NULL,
    [image] nvarchar(150) NOT NULL,
    [desc] nvarchar(max) NOT NULL,
    [numDays] int NULL,
    [displayDate] date NOT NULL,
    CONSTRAINT [PK_Offers] PRIMARY KEY ([id]),
    CONSTRAINT [FK_Offers_Clients] FOREIGN KEY ([clientId]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_Offers_ProductsOrServices] FOREIGN KEY ([prodOrServId]) REFERENCES [ProductsOrServices] ([id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Ratings] (
    [ID] int NOT NULL IDENTITY,
    [ProductOrServeID] int NOT NULL,
    [ClientID] int NOT NULL,
    [UserID] int NOT NULL,
    [Rate] int NOT NULL,
    CONSTRAINT [PK_Ratings] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Ratings_AppUsers_UserID] FOREIGN KEY ([UserID]) REFERENCES [AppUsers] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Ratings_Clients_ClientID] FOREIGN KEY ([ClientID]) REFERENCES [Clients] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Ratings_ProductsOrServices_ProductOrServeID] FOREIGN KEY ([ProductOrServeID]) REFERENCES [ProductsOrServices] ([id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [RequestDetails] (
    [id] int NOT NULL IDENTITY,
    [prodOrServID] int NOT NULL,
    [clientID] int NULL,
    [quantity] float NULL,
    [Price] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [desc] nvarchar(max) NULL,
    [State] nvarchar(50) NULL,
    [RequestId] int NULL,
    [ReceiverSign] bit NOT NULL,
    CONSTRAINT [PK_RequestDetails] PRIMARY KEY ([id]),
    CONSTRAINT [FK_RequestDetails_Clients] FOREIGN KEY ([clientID]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_RequestDetails_Products] FOREIGN KEY ([prodOrServID]) REFERENCES [ProductsOrServices] ([id]),
    CONSTRAINT [FK_RequestDetails_Requests] FOREIGN KEY ([RequestId]) REFERENCES [Requests] ([id])
);
');
 EXEC(N'
CREATE TABLE [CLientFeatureSubscriptions] (
    [ID] int NOT NULL IDENTITY,
    [CLientID] int NOT NULL,
    [FeatureSUbscriptionID] int NOT NULL,
    [TotalValue] int NOT NULL,
    [Valuetype] nvarchar(max) NULL,
    [OperationKey] nvarchar(80) NULL,
    [IsManaged] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [IsFreePlan] bit NOT NULL,
    [StartDate] datetime2 NULL,
    [EndDate] datetime2 NULL,
    [BillingPeriodMonths] int NOT NULL,
    [PlanName] nvarchar(100) NULL,
    [PlanNameEn] nvarchar(100) NULL,
    [Currency] nvarchar(3) NULL,
    [BaseAmount] decimal(18,2) NOT NULL,
    [TaxRate] decimal(18,2) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [ActiveListingLimit] int NOT NULL,
    [ListingDurationDays] int NOT NULL,
    [MaxImages] int NOT NULL,
    [TeamMembersLimit] int NOT NULL,
    [MonthlyPromotionCredits] int NOT NULL,
    [CreatedByUserId] int NULL,
    CONSTRAINT [PK_CLientFeatureSubscriptions] PRIMARY KEY ([ID]),
    CONSTRAINT [CK_CLientFeatureSubscriptions_Managed] CHECK ([IsManaged]=0 OR ([StartDate] IS NOT NULL AND [PlanName] IS NOT NULL AND [PlanNameEn] IS NOT NULL AND [Currency] IS NOT NULL AND [BillingPeriodMonths] IN (1,3,12) AND (([IsFreePlan]=1 AND [EndDate] IS NULL) OR ([IsFreePlan]=0 AND [EndDate] IS NOT NULL AND [EndDate]>[StartDate])) AND [ActiveListingLimit]>=0 AND [ListingDurationDays]>=1 AND [MaxImages] BETWEEN 1 AND 40 AND [TeamMembersLimit]>=1 AND [MonthlyPromotionCredits]>=0 AND [BaseAmount]>=0 AND [TotalAmount]>=0 AND [TaxRate] BETWEEN 0 AND 100)),
    CONSTRAINT [FK_CLientFeatureSubscriptions_AppUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_CLientFeatureSubscriptions_Clients_CLientID] FOREIGN KEY ([CLientID]) REFERENCES [Clients] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CLientFeatureSubscriptions_FetureSubscriptions_FeatureSUbscriptionID] FOREIGN KEY ([FeatureSUbscriptionID]) REFERENCES [FetureSubscriptions] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [Orders] (
    [Id] int NOT NULL IDENTITY,
    [ClientId] int NULL,
    [CreatedByUserId] int NULL,
    [UpdatedByUserId] int NULL,
    [CreatedOn] datetime2 NULL,
    [UpdatedOn] datetime2 NULL,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [DateIn] datetime2 NOT NULL,
    [DateOut] datetime2 NULL,
    [State] bit NOT NULL,
    [Area_Id] int NOT NULL,
    [Type_Id] int NOT NULL,
    [User_Id] int NOT NULL,
    [Product_Id] int NOT NULL,
    [Value] float NOT NULL,
    [Latute] float NOT NULL,
    [Longute] float NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_AppUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_Orders_AppUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_Orders_AppUsers_User_Id] FOREIGN KEY ([User_Id]) REFERENCES [AppUsers] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Orders_Areaes_Area_Id] FOREIGN KEY ([Area_Id]) REFERENCES [Areaes] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Orders_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_Orders_ProductsOrServices_Product_Id] FOREIGN KEY ([Product_Id]) REFERENCES [ProductsOrServices] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Orders_TypeOfOrders_Type_Id] FOREIGN KEY ([Type_Id]) REFERENCES [TypeOfOrders] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [ClientDocumentFiles] (
    [Id] int NOT NULL IDENTITY,
    [ClientDocumentId] int NOT NULL,
    [StorageName] nvarchar(50) NOT NULL,
    [OriginalName] nvarchar(150) NOT NULL,
    [ContentType] nvarchar(100) NOT NULL,
    [Length] bigint NOT NULL,
    [FileHash] nvarchar(64) NOT NULL,
    CONSTRAINT [PK_ClientDocumentFiles] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientDocumentFiles_Length] CHECK ([Length] > 0 AND [Length] <= 26214400),
    CONSTRAINT [FK_ClientDocumentFiles_ClientDocuments_ClientDocumentId] FOREIGN KEY ([ClientDocumentId]) REFERENCES [ClientDocuments] ([Id])
);
');
 EXEC(N'
CREATE TABLE [ClientPackageRequests] (
    [Id] int NOT NULL IDENTITY,
    [ClientId] int NOT NULL,
    [RequestedByUserId] int NOT NULL,
    [PlanId] int NOT NULL,
    [PlanName] nvarchar(150) NOT NULL,
    [PlanNameEn] nvarchar(150) NOT NULL,
    [BillingPeriodMonths] int NOT NULL,
    [PriceBeforeTax] decimal(18,2) NOT NULL,
    [TaxRate] decimal(5,2) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Currency] nvarchar(3) NOT NULL,
    [OperationKey] nvarchar(80) NOT NULL,
    [Status] int NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [ReviewedOn] datetime2 NULL,
    [ReviewedByUserId] int NULL,
    [ReviewNote] nvarchar(1000) NULL,
    [ClientSubscriptionId] int NULL,
    [RowVersion] rowversion NULL,
    CONSTRAINT [PK_ClientPackageRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_ClientPackageRequests_Values] CHECK ([Status] IN (0,1,2) AND [BillingPeriodMonths] IN (1,3,12) AND [PriceBeforeTax]>=0 AND [TaxRate] BETWEEN 0 AND 100 AND [TotalAmount]>=0),
    CONSTRAINT [FK_ClientPackageRequests_AppUsers_RequestedByUserId] FOREIGN KEY ([RequestedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientPackageRequests_AppUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_ClientPackageRequests_CLientFeatureSubscriptions_ClientSubscriptionId] FOREIGN KEY ([ClientSubscriptionId]) REFERENCES [CLientFeatureSubscriptions] ([ID]),
    CONSTRAINT [FK_ClientPackageRequests_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_ClientPackageRequests_FetureSubscriptions_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [FetureSubscriptions] ([Id])
);
');
 EXEC(N'
CREATE TABLE [PromotionCreditLedgers] (
    [Id] int NOT NULL IDENTITY,
    [ClientSubscriptionId] int NOT NULL,
    [ClientId] int NOT NULL,
    [PeriodStart] datetime2 NOT NULL,
    [ExpiresOn] datetime2 NOT NULL,
    [Delta] int NOT NULL,
    [ReasonCode] nvarchar(40) NOT NULL,
    [Note] nvarchar(1000) NULL,
    [OperationKey] nvarchar(80) NOT NULL,
    [CreatedByUserId] int NULL,
    [CreatedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_PromotionCreditLedgers] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_PromotionCreditLedgers_Period] CHECK ([ExpiresOn]>[PeriodStart] AND [Delta]<>0),
    CONSTRAINT [FK_PromotionCreditLedgers_AppUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_PromotionCreditLedgers_CLientFeatureSubscriptions_ClientSubscriptionId] FOREIGN KEY ([ClientSubscriptionId]) REFERENCES [CLientFeatureSubscriptions] ([ID]),
    CONSTRAINT [FK_PromotionCreditLedgers_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id])
);
');
 EXEC(N'
CREATE TABLE [FaildsOrders] (
    [Id] int NOT NULL IDENTITY,
    [IdFailds] int NOT NULL,
    [QtyFailds] nvarchar(max) NULL,
    [OrderId] int NOT NULL,
    CONSTRAINT [PK_FaildsOrders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FaildsOrders_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_FaildsOrders_ProductFields_IdFailds] FOREIGN KEY ([IdFailds]) REFERENCES [ProductFields] ([id])
);
');
 EXEC(N'
CREATE TABLE [ImageOrder] (
    [Id] int NOT NULL IDENTITY,
    [Url] nvarchar(max) NOT NULL,
    [Primery] bit NOT NULL,
    [ImageOrderId] int NOT NULL,
    CONSTRAINT [PK_ImageOrder] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ImageOrder_Orders_ImageOrderId] FOREIGN KEY ([ImageOrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [OrderHistories] (
    [Id] int NOT NULL IDENTITY,
    [OriginalOrderId] int NOT NULL,
    [OrderId] int NULL,
    [ClientId] int NULL,
    [OwnerUserId] int NOT NULL,
    [ActorUserId] int NULL,
    [Action] nvarchar(30) NOT NULL,
    [Source] nvarchar(20) NOT NULL,
    [OccurredOn] datetime2 NOT NULL,
    [OrderTitle] nvarchar(max) NOT NULL,
    [Price] float NOT NULL,
    [State] bit NOT NULL,
    [DateIn] datetime2 NOT NULL,
    [DateOut] datetime2 NULL,
    [ChangedFields] nvarchar(500) NULL,
    CONSTRAINT [PK_OrderHistories] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_OrderHistories_Action] CHECK ([Action] IN (''Baseline'',''Created'',''Published'',''Paused'',''Republished'',''Updated'',''MediaUpdated'',''Deleted'')),
    CONSTRAINT [FK_OrderHistories_AppUsers_ActorUserId] FOREIGN KEY ([ActorUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_OrderHistories_AppUsers_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_OrderHistories_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_OrderHistories_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE SET NULL
);
');
 EXEC(N'
CREATE TABLE [ProductData] (
    [id] int NOT NULL IDENTITY,
    [ProdOrServID] int NULL,
    [clientID] int NULL,
    [productFieldID] int NULL,
    [Id_Order] int NOT NULL,
    [OrdersId] int NULL,
    CONSTRAINT [PK_ProductData] PRIMARY KEY ([id]),
    CONSTRAINT [FK_ProductData_Clients] FOREIGN KEY ([clientID]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_ProductData_Orders_OrdersId] FOREIGN KEY ([OrdersId]) REFERENCES [Orders] ([Id]),
    CONSTRAINT [FK_ProductData_ProductFields] FOREIGN KEY ([productFieldID]) REFERENCES [ProductFields] ([id]),
    CONSTRAINT [FK_ProductData_Products] FOREIGN KEY ([ProdOrServID]) REFERENCES [ProductsOrServices] ([id])
);
');
 EXEC(N'
CREATE TABLE [SavedOrders] (
    [ID] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [OrderId] int NOT NULL,
    [savedon] datetime2 NOT NULL,
    [clientId] int NOT NULL,
    [IsSaved] bit NOT NULL,
    CONSTRAINT [PK_SavedOrders] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_SavedOrders_AppUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_SavedOrders_Clients_clientId] FOREIGN KEY ([clientId]) REFERENCES [Clients] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SavedOrders_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [UserRequests] (
    [RequestId] int NOT NULL IDENTITY,
    [UserId] int NULL,
    [ClientId] int NOT NULL,
    [OrderId] int NULL,
    [OriginalOrderId] int NULL,
    [ContactName] nvarchar(100) NULL,
    [ContactPhone] nvarchar(24) NULL,
    [ContactEmail] nvarchar(254) NULL,
    [ContactConsentOn] datetime2 NULL,
    [GuestAccessHash] nvarchar(64) NULL,
    [IsInterest] bit NOT NULL DEFAULT CAST(0 AS bit),
    [InterestType] int NULL,
    [OrderTitle] nvarchar(max) NULL,
    [UpdatedOn] datetime2 NULL,
    [UserReadOn] datetime2 NULL,
    [ClientReadOn] datetime2 NULL,
    [RowVersion] rowversion NULL,
    [Message] nvarchar(max) NULL,
    [SendedOn] datetime2 NOT NULL,
    [ClientReply] nvarchar(max) NULL,
    [ReplayedON] datetime2 NOT NULL,
    [State] int NOT NULL,
    CONSTRAINT [PK_UserRequests] PRIMARY KEY ([RequestId]),
    CONSTRAINT [CK_UserRequests_Guest] CHECK (UserId IS NOT NULL OR (IsInterest=1 AND ContactName IS NOT NULL AND ContactPhone IS NOT NULL AND ContactConsentOn IS NOT NULL AND GuestAccessHash IS NOT NULL)),
    CONSTRAINT [CK_UserRequests_Interest] CHECK (IsInterest=0 OR (InterestType IS NOT NULL AND InterestType IN (1,2) AND State BETWEEN 0 AND 3 AND OrderTitle IS NOT NULL AND UpdatedOn IS NOT NULL)),
    CONSTRAINT [FK_UserRequests_AppUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_UserRequests_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_UserRequests_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE SET NULL
);
');
 EXEC(N'
CREATE TABLE [OrderPromotions] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NULL,
    [OriginalOrderId] int NULL,
    [ClientId] int NOT NULL,
    [ClientSubscriptionId] int NOT NULL,
    [PromotionProductId] int NOT NULL,
    [CreditLedgerId] int NOT NULL,
    [OrderTitle] nvarchar(max) NOT NULL,
    [ProductName] nvarchar(100) NOT NULL,
    [ProductNameEn] nvarchar(100) NOT NULL,
    [CreditCost] int NOT NULL,
    [DurationDays] int NOT NULL,
    [StartsOn] datetime2 NOT NULL,
    [EndsOn] datetime2 NOT NULL,
    [AccessEndsOn] datetime2 NOT NULL,
    [CreatedByUserId] int NOT NULL,
    [StoppedOn] datetime2 NULL,
    [StoppedByUserId] int NULL,
    [OperationKey] nvarchar(80) NOT NULL,
    CONSTRAINT [PK_OrderPromotions] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_OrderPromotions_Terms] CHECK ([CreditCost] BETWEEN 1 AND 1000000 AND [DurationDays] BETWEEN 1 AND 90 AND [EndsOn]>[StartsOn]),
    CONSTRAINT [FK_OrderPromotions_AppUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_OrderPromotions_AppUsers_StoppedByUserId] FOREIGN KEY ([StoppedByUserId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_OrderPromotions_CLientFeatureSubscriptions_ClientSubscriptionId] FOREIGN KEY ([ClientSubscriptionId]) REFERENCES [CLientFeatureSubscriptions] ([ID]),
    CONSTRAINT [FK_OrderPromotions_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([id]),
    CONSTRAINT [FK_OrderPromotions_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_OrderPromotions_PromotionCreditLedgers_CreditLedgerId] FOREIGN KEY ([CreditLedgerId]) REFERENCES [PromotionCreditLedgers] ([Id]),
    CONSTRAINT [FK_OrderPromotions_PromotionProducts_PromotionProductId] FOREIGN KEY ([PromotionProductId]) REFERENCES [PromotionProducts] ([Id])
);
');
 EXEC(N'
CREATE TABLE [Maintenances] (
    [ID] int NOT NULL,
    [ProductDataID] int NOT NULL,
    [DealerID] int NOT NULL,
    [Image] nvarchar(max) NULL,
    [Desc] nvarchar(max) NULL,
    [Date] datetime2 NOT NULL,
    [UserID] int NOT NULL,
    CONSTRAINT [PK_Maintenances] PRIMARY KEY ([ID]),
    CONSTRAINT [FK_Maintenances_AppUsers_UserID] FOREIGN KEY ([UserID]) REFERENCES [AppUsers] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Maintenances_Clients_DealerID] FOREIGN KEY ([DealerID]) REFERENCES [Clients] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Maintenances_ProductData_ProductDataID] FOREIGN KEY ([ProductDataID]) REFERENCES [ProductData] ([id]) ON DELETE CASCADE
);
');
 EXEC(N'
CREATE TABLE [UserRequestEvents] (
    [Id] int NOT NULL IDENTITY,
    [RequestId] int NOT NULL,
    [ActorId] int NULL,
    [EventType] nvarchar(30) NOT NULL,
    [OccurredOn] datetime2 NOT NULL,
    CONSTRAINT [PK_UserRequestEvents] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_UserRequestEvents_Type] CHECK (EventType IN (N''Created'',N''Contacted'',N''Closed'',N''Cancelled'',N''Reopened'',N''AccountLinked'')),
    CONSTRAINT [FK_UserRequestEvents_AppUsers_ActorId] FOREIGN KEY ([ActorId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_UserRequestEvents_UserRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [UserRequests] ([RequestId])
);
');
 EXEC(N'
CREATE TABLE [UserRequestMessages] (
    [Id] int NOT NULL IDENTITY,
    [RequestId] int NOT NULL,
    [SenderId] int NULL,
    [FromClient] bit NOT NULL,
    [Body] nvarchar(2000) NOT NULL,
    [SentOn] datetime2 NOT NULL,
    [ReadOn] datetime2 NULL,
    [OperationKey] nvarchar(80) NOT NULL,
    CONSTRAINT [PK_UserRequestMessages] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_UserRequestMessages_Body] CHECK (LEN(LTRIM(RTRIM(Body)))>0),
    CONSTRAINT [FK_UserRequestMessages_AppUsers_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [AppUsers] ([id]),
    CONSTRAINT [FK_UserRequestMessages_UserRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [UserRequests] ([RequestId])
);
');
 EXEC(N'
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''Id'', N''CanManageDocuments'', N''CanManageInterests'', N''CanManageOrders'', N''CanManagePromotions'', N''CanManageUsers'', N''Name'', N''NameEn'', N''State'') AND [object_id] = OBJECT_ID(N''[ClientUserRoles]''))
    SET IDENTITY_INSERT [ClientUserRoles] ON;
INSERT INTO [ClientUserRoles] ([Id], [CanManageDocuments], [CanManageInterests], [CanManageOrders], [CanManagePromotions], [CanManageUsers], [Name], [NameEn], [State])
VALUES (1, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''مدير'', N''Manager'', CAST(1 AS bit)),
(2, CAST(0 AS bit), CAST(0 AS bit), CAST(1 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''مسؤول إعلانات'', N''Listing editor'', CAST(1 AS bit)),
(3, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''مسؤول تواصل'', N''Contact agent'', CAST(1 AS bit)),
(4, CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), CAST(0 AS bit), N''مشاهدة فقط'', N''Viewer'', CAST(1 AS bit));
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''Id'', N''CanManageDocuments'', N''CanManageInterests'', N''CanManageOrders'', N''CanManagePromotions'', N''CanManageUsers'', N''Name'', N''NameEn'', N''State'') AND [object_id] = OBJECT_ID(N''[ClientUserRoles]''))
    SET IDENTITY_INSERT [ClientUserRoles] OFF;
');
 EXEC(N'
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''Id'', N''CreditCost'', N''DurationDays'', N''Name'', N''NameEn'', N''State'') AND [object_id] = OBJECT_ID(N''[PromotionProducts]''))
    SET IDENTITY_INSERT [PromotionProducts] ON;
INSERT INTO [PromotionProducts] ([Id], [CreditCost], [DurationDays], [Name], [NameEn], [State])
VALUES (1, 1, 7, N''إعلان مميز — ٧ أيام'', N''Featured listing — 7 days'', CAST(1 AS bit));
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''Id'', N''CreditCost'', N''DurationDays'', N''Name'', N''NameEn'', N''State'') AND [object_id] = OBJECT_ID(N''[PromotionProducts]''))
    SET IDENTITY_INSERT [PromotionProducts] OFF;
');
 EXEC(N'
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''Id'', N''Name'') AND [object_id] = OBJECT_ID(N''[Role]''))
    SET IDENTITY_INSERT [Role] ON;
INSERT INTO [Role] ([Id], [Name])
VALUES (1, N''Admin''),
(2, N''Client''),
(3, N''User''),
(4, N''Supervisor''),
(5, N''ClientUser'');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''Id'', N''Name'') AND [object_id] = OBJECT_ID(N''[Role]''))
    SET IDENTITY_INSERT [Role] OFF;
');
 EXEC(N'
CREATE INDEX [IX_Advertisment_CategoryID] ON [Advertisment] ([CategoryID]);
');
 EXEC(N'
CREATE INDEX [IX_AdvImage_AdvertismentID] ON [AdvImage] ([AdvertismentID]);
');
 EXEC(N'
CREATE INDEX [IX_AppUsers_NormalizedPhone_roleID] ON [AppUsers] ([NormalizedPhone], [roleID]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_AppUsers_PhoneLoginKey] ON [AppUsers] ([PhoneLoginKey]) WHERE [PhoneLoginKey] IS NOT NULL;
');
 EXEC(N'
CREATE INDEX [IX_AppUsers_roleID] ON [AppUsers] ([roleID]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_Users] ON [AppUsers] ([id]);
');
 EXEC(N'
CREATE INDEX [IX_Areaes_CityId] ON [Areaes] ([CityId]);
');
 EXEC(N'
CREATE INDEX [IX_Categories_industryID] ON [Categories] ([industryID]);
');
 EXEC(N'
CREATE INDEX [IX_Cites_GovernmentId] ON [Cites] ([GovernmentId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientDocumentFiles_ClientDocumentId] ON [ClientDocumentFiles] ([ClientDocumentId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientDocumentFiles_StorageName] ON [ClientDocumentFiles] ([StorageName]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientDocuments_ClientId_ClientTypeDocumentId_Version] ON [ClientDocuments] ([ClientId], [ClientTypeDocumentId], [Version]);
');
 EXEC(N'
CREATE INDEX [IX_ClientDocuments_ClientTypeDocumentId] ON [ClientDocuments] ([ClientTypeDocumentId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientDocuments_ReviewedByUserId] ON [ClientDocuments] ([ReviewedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientDocuments_SubmittedByUserId] ON [ClientDocuments] ([SubmittedByUserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_CLientFeatureSubscriptions_CLientID] ON [CLientFeatureSubscriptions] ([CLientID]) WHERE [IsManaged] = 1 AND [IsActive] = 1;
');
 EXEC(N'
CREATE INDEX [IX_CLientFeatureSubscriptions_CreatedByUserId] ON [CLientFeatureSubscriptions] ([CreatedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_CLientFeatureSubscriptions_FeatureSUbscriptionID] ON [CLientFeatureSubscriptions] ([FeatureSUbscriptionID]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_CLientFeatureSubscriptions_OperationKey] ON [CLientFeatureSubscriptions] ([OperationKey]) WHERE [OperationKey] IS NOT NULL;
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientPackageRequests_ClientId] ON [ClientPackageRequests] ([ClientId]) WHERE [Status] = 0;
');
 EXEC(N'
CREATE INDEX [IX_ClientPackageRequests_ClientSubscriptionId] ON [ClientPackageRequests] ([ClientSubscriptionId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientPackageRequests_OperationKey] ON [ClientPackageRequests] ([OperationKey]);
');
 EXEC(N'
CREATE INDEX [IX_ClientPackageRequests_PlanId] ON [ClientPackageRequests] ([PlanId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientPackageRequests_RequestedByUserId] ON [ClientPackageRequests] ([RequestedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientPackageRequests_ReviewedByUserId] ON [ClientPackageRequests] ([ReviewedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientPackageRequests_Status_CreatedOn] ON [ClientPackageRequests] ([Status], [CreatedOn]);
');
 EXEC(N'
CREATE INDEX [IX_Clients_ClientTypeId] ON [Clients] ([ClientTypeId]);
');
 EXEC(N'
CREATE INDEX [IX_Clients_industryID] ON [Clients] ([industryID]);
');
 EXEC(N'
CREATE INDEX [IX_Clients_userID] ON [Clients] ([userID]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientTypeDocuments_ClientTypeId_DocumentTypeId] ON [ClientTypeDocuments] ([ClientTypeId], [DocumentTypeId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientTypeDocuments_DocumentTypeId] ON [ClientTypeDocuments] ([DocumentTypeId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientTypes_Name] ON [ClientTypes] ([Name]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientTypes_NameEn] ON [ClientTypes] ([NameEn]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientUserRoles_Name] ON [ClientUserRoles] ([Name]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientUserRoles_NameEn] ON [ClientUserRoles] ([NameEn]);
');
 EXEC(N'
CREATE INDEX [IX_ClientUsers_ClientId] ON [ClientUsers] ([ClientId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientUsers_ClientUserRoleId] ON [ClientUsers] ([ClientUserRoleId]);
');
 EXEC(N'
CREATE INDEX [IX_ClientUsers_CreatedByUserId] ON [ClientUsers] ([CreatedByUserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientUsers_NormalizedUserName] ON [ClientUsers] ([NormalizedUserName]);
');
 EXEC(N'
CREATE INDEX [IX_ClientUsers_UpdatedByUserId] ON [ClientUsers] ([UpdatedByUserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_ClientUsers_UserId] ON [ClientUsers] ([UserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_DocumentTypes_Name] ON [DocumentTypes] ([Name]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_DocumentTypes_NameEn] ON [DocumentTypes] ([NameEn]);
');
 EXEC(N'
CREATE INDEX [IX_FaildsOrders_IdFailds] ON [FaildsOrders] ([IdFailds]);
');
 EXEC(N'
CREATE INDEX [IX_FaildsOrders_OrderId] ON [FaildsOrders] ([OrderId]);
');
 EXEC(N'
CREATE INDEX [IX_FeaturesClients_client_id] ON [FeaturesClients] ([client_id]);
');
 EXEC(N'
CREATE INDEX [IX_FeaturesClients_feature_id] ON [FeaturesClients] ([feature_id]);
');
 EXEC(N'
CREATE INDEX [IX_FetureSubscriptions_Id_Subscriptiontype] ON [FetureSubscriptions] ([Id_Subscriptiontype]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_FetureSubscriptions_IsDefaultFree] ON [FetureSubscriptions] ([IsDefaultFree]) WHERE [IsDefaultFree] = 1 AND [State] = 1 AND [IsConfigured] = 1;
');
 EXEC(N'
CREATE INDEX [IX_Governorates_CountryID] ON [Governorates] ([CountryID]);
');
 EXEC(N'
CREATE INDEX [IX_ImageOrder_ImageOrderId] ON [ImageOrder] ([ImageOrderId]);
');
 EXEC(N'
CREATE INDEX [IX_IndustryCategories_categoryID] ON [IndustryCategories] ([categoryID]);
');
 EXEC(N'
CREATE INDEX [IX_IndustryCategories_industryID] ON [IndustryCategories] ([industryID]);
');
 EXEC(N'
CREATE INDEX [IX_Maintenances_DealerID] ON [Maintenances] ([DealerID]);
');
 EXEC(N'
CREATE INDEX [IX_Maintenances_ProductDataID] ON [Maintenances] ([ProductDataID]);
');
 EXEC(N'
CREATE INDEX [IX_Maintenances_UserID] ON [Maintenances] ([UserID]);
');
 EXEC(N'
CREATE INDEX [IX_Offers_clientId] ON [Offers] ([clientId]);
');
 EXEC(N'
CREATE INDEX [IX_Offers_prodOrServId] ON [Offers] ([prodOrServId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderHistories_ActorUserId] ON [OrderHistories] ([ActorUserId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderHistories_ClientId_OccurredOn] ON [OrderHistories] ([ClientId], [OccurredOn]);
');
 EXEC(N'
CREATE INDEX [IX_OrderHistories_OrderId] ON [OrderHistories] ([OrderId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderHistories_OriginalOrderId_Id] ON [OrderHistories] ([OriginalOrderId], [Id]);
');
 EXEC(N'
CREATE INDEX [IX_OrderHistories_OwnerUserId] ON [OrderHistories] ([OwnerUserId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_ClientId_StartsOn] ON [OrderPromotions] ([ClientId], [StartsOn]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_ClientSubscriptionId] ON [OrderPromotions] ([ClientSubscriptionId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_CreatedByUserId] ON [OrderPromotions] ([CreatedByUserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_OrderPromotions_CreditLedgerId] ON [OrderPromotions] ([CreditLedgerId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_OrderPromotions_OperationKey] ON [OrderPromotions] ([OperationKey]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_OrderId_EndsOn] ON [OrderPromotions] ([OrderId], [EndsOn]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_OriginalOrderId] ON [OrderPromotions] ([OriginalOrderId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_PromotionProductId] ON [OrderPromotions] ([PromotionProductId]);
');
 EXEC(N'
CREATE INDEX [IX_OrderPromotions_StoppedByUserId] ON [OrderPromotions] ([StoppedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_Area_Id] ON [Orders] ([Area_Id]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_ClientId] ON [Orders] ([ClientId]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_CreatedByUserId] ON [Orders] ([CreatedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_Product_Id] ON [Orders] ([Product_Id]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_Type_Id] ON [Orders] ([Type_Id]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_UpdatedByUserId] ON [Orders] ([UpdatedByUserId]);
');
 EXEC(N'
CREATE INDEX [IX_Orders_User_Id] ON [Orders] ([User_Id]);
');
 EXEC(N'
CREATE INDEX [IX_ProductData_clientID] ON [ProductData] ([clientID]);
');
 EXEC(N'
CREATE INDEX [IX_ProductData_OrdersId] ON [ProductData] ([OrdersId]);
');
 EXEC(N'
CREATE INDEX [IX_ProductData_ProdOrServID] ON [ProductData] ([ProdOrServID]);
');
 EXEC(N'
CREATE INDEX [IX_ProductData_productFieldID] ON [ProductData] ([productFieldID]);
');
 EXEC(N'
CREATE INDEX [IX_ProductFields_fieldID] ON [ProductFields] ([fieldID]);
');
 EXEC(N'
CREATE INDEX [IX_ProductFields_ProdOrServID] ON [ProductFields] ([ProdOrServID]);
');
 EXEC(N'
CREATE INDEX [IX_ProductsOrServices_categoryID] ON [ProductsOrServices] ([categoryID]);
');
 EXEC(N'
CREATE INDEX [IX_PromotionCreditLedgers_ClientId] ON [PromotionCreditLedgers] ([ClientId]);
');
 EXEC(N'
CREATE INDEX [IX_PromotionCreditLedgers_ClientSubscriptionId_PeriodStart] ON [PromotionCreditLedgers] ([ClientSubscriptionId], [PeriodStart]);
');
 EXEC(N'
CREATE INDEX [IX_PromotionCreditLedgers_CreatedByUserId] ON [PromotionCreditLedgers] ([CreatedByUserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_PromotionCreditLedgers_OperationKey] ON [PromotionCreditLedgers] ([OperationKey]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_PromotionProducts_Name] ON [PromotionProducts] ([Name]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_PromotionProducts_NameEn] ON [PromotionProducts] ([NameEn]);
');
 EXEC(N'
CREATE INDEX [IX_Ratings_ClientID] ON [Ratings] ([ClientID]);
');
 EXEC(N'
CREATE INDEX [IX_Ratings_ProductOrServeID] ON [Ratings] ([ProductOrServeID]);
');
 EXEC(N'
CREATE INDEX [IX_Ratings_UserID] ON [Ratings] ([UserID]);
');
 EXEC(N'
CREATE INDEX [IX_RequestDetails_clientID] ON [RequestDetails] ([clientID]);
');
 EXEC(N'
CREATE INDEX [IX_RequestDetails_prodOrServID] ON [RequestDetails] ([prodOrServID]);
');
 EXEC(N'
CREATE INDEX [IX_RequestDetails_RequestId] ON [RequestDetails] ([RequestId]);
');
 EXEC(N'
CREATE INDEX [IX_Requests_userID] ON [Requests] ([userID]);
');
 EXEC(N'
CREATE INDEX [IX_RolePrivilage_PrivilageID] ON [RolePrivilage] ([PrivilageID]);
');
 EXEC(N'
CREATE INDEX [IX_RolePrivilage_RoleID] ON [RolePrivilage] ([RoleID]);
');
 EXEC(N'
CREATE INDEX [IX_SavedOrders_clientId] ON [SavedOrders] ([clientId]);
');
 EXEC(N'
CREATE INDEX [IX_SavedOrders_OrderId] ON [SavedOrders] ([OrderId]);
');
 EXEC(N'
CREATE INDEX [IX_SavedOrders_UserId] ON [SavedOrders] ([UserId]);
');
 EXEC(N'
CREATE INDEX [IX_Subscriptiontypes_SubscriptionId] ON [Subscriptiontypes] ([SubscriptionId]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequestEvents_ActorId] ON [UserRequestEvents] ([ActorId]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequestEvents_RequestId_Id] ON [UserRequestEvents] ([RequestId], [Id]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_UserRequestMessages_OperationKey] ON [UserRequestMessages] ([OperationKey]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequestMessages_RequestId_Id] ON [UserRequestMessages] ([RequestId], [Id]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequestMessages_SenderId] ON [UserRequestMessages] ([SenderId]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequests_ClientId] ON [UserRequests] ([ClientId]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequests_ClientId_IsInterest_State_UpdatedOn] ON [UserRequests] ([ClientId], [IsInterest], [State], [UpdatedOn]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_UserRequests_GuestAccessHash_OrderId] ON [UserRequests] ([GuestAccessHash], [OrderId]) WHERE [GuestAccessHash] IS NOT NULL AND [UserId] IS NULL AND [IsInterest] = 1 AND [OrderId] IS NOT NULL;
');
 EXEC(N'
CREATE INDEX [IX_UserRequests_OrderId] ON [UserRequests] ([OrderId]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequests_OriginalOrderId] ON [UserRequests] ([OriginalOrderId]);
');
 EXEC(N'
CREATE INDEX [IX_UserRequests_UserId] ON [UserRequests] ([UserId]);
');
 EXEC(N'
CREATE UNIQUE INDEX [IX_UserRequests_UserId_OrderId] ON [UserRequests] ([UserId], [OrderId]) WHERE [IsInterest] = 1 AND [OrderId] IS NOT NULL AND [UserId] IS NOT NULL;
');
 EXEC(N'CREATE TABLE dbo.__EFMigrationsHistory(MigrationId nvarchar(150) NOT NULL CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY,ProductVersion nvarchar(32) NOT NULL)');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210216132726_test1'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210216134455_storeg'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210314130013_Rate'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210314130618_UserRate'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210316083404_UseRequest16-03'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210316084407_UserReq-UpdatMsg'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210316133321_changeState'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210316163548_SaveOrders'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210318131348_ClientSaved'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210319133205_19-03'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210321112743_20-03'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210321124041_21-03'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210321225213_valueandtotalval2-03'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20210323121342_SavedOrderFlag'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101120000_ClientTypes'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101170000_ClientTypeLink'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101190000_DocumentRequirements'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101200000_ClientDocumentUploads'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101210000_ClientUsers'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101220000_PackageCatalog'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101230000_PackageSubscriptions'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261101233000_OrderPromotions'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261102010000_UserRequestInterests'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261102023000_GuestInterests'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261102040000_OrderHistory'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261102140000_PackageUpgradeRequests'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261102190000_AccountSecurity'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261109190000_AdministrationAccess'',N''10.0.14'')');
 EXEC(N'INSERT dbo.__EFMigrationsHistory VALUES(N''20261111150000_SiteContactSettings'',N''10.0.14'')');
 COMMIT TRANSACTION;
END TRY
BEGIN CATCH
 IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
