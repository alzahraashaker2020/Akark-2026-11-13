using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class PackageCatalog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        { migrationBuilder.Sql(@"EXEC(N'ALTER TABLE dbo.FetureSubscriptions ADD
 [NameEn] nvarchar(100) NULL,
 [DescriptionEn] nvarchar(2000) NULL,
 [IsConfigured] bit NOT NULL CONSTRAINT DF_FetureSubscriptions_IsConfigured DEFAULT(0),
 [State] bit NOT NULL CONSTRAINT DF_FetureSubscriptions_State DEFAULT(1),
 [IsDefaultFree] bit NOT NULL CONSTRAINT DF_FetureSubscriptions_IsDefaultFree DEFAULT(0),
 [ActiveListingLimit] int NOT NULL CONSTRAINT DF_FetureSubscriptions_ActiveListingLimit DEFAULT(0),
 [ListingDurationDays] int NOT NULL CONSTRAINT DF_FetureSubscriptions_ListingDurationDays DEFAULT(30),
 [MaxImages] int NOT NULL CONSTRAINT DF_FetureSubscriptions_MaxImages DEFAULT(8),
 [TeamMembersLimit] int NOT NULL CONSTRAINT DF_FetureSubscriptions_TeamMembersLimit DEFAULT(1),
 [MonthlyPromotionCredits] int NOT NULL CONSTRAINT DF_FetureSubscriptions_MonthlyPromotionCredits DEFAULT(0),
 [MonthlyPrice] decimal(18,2) NOT NULL CONSTRAINT DF_FetureSubscriptions_MonthlyPrice DEFAULT(0),
 [QuarterlyPrice] decimal(18,2) NOT NULL CONSTRAINT DF_FetureSubscriptions_QuarterlyPrice DEFAULT(0),
 [AnnualPrice] decimal(18,2) NOT NULL CONSTRAINT DF_FetureSubscriptions_AnnualPrice DEFAULT(0),
 [TaxRate] decimal(18,2) NOT NULL CONSTRAINT DF_FetureSubscriptions_TaxRate DEFAULT(0),
 [Currency] nvarchar(3) NULL;');
EXEC(N'ALTER TABLE dbo.FetureSubscriptions ADD CONSTRAINT CK_FetureSubscriptions_Limits CHECK([ActiveListingLimit] BETWEEN 0 AND 100000 AND [ListingDurationDays] BETWEEN 1 AND 3650 AND [MaxImages] BETWEEN 1 AND 40 AND [TeamMembersLimit] BETWEEN 1 AND 1000 AND [MonthlyPromotionCredits] BETWEEN 0 AND 1000000);');
EXEC(N'ALTER TABLE dbo.FetureSubscriptions ADD CONSTRAINT CK_FetureSubscriptions_Prices CHECK([MonthlyPrice] BETWEEN 0 AND 1000000000 AND [QuarterlyPrice] BETWEEN 0 AND 1000000000 AND [AnnualPrice] BETWEEN 0 AND 1000000000 AND [TaxRate] BETWEEN 0 AND 100);');
EXEC(N'ALTER TABLE dbo.FetureSubscriptions ADD CONSTRAINT CK_FetureSubscriptions_Configured CHECK([IsConfigured]=0 OR ([NameEn] IS NOT NULL AND LEN(LTRIM(RTRIM([NameEn]))) BETWEEN 1 AND 100 AND [DescriptionEn] IS NOT NULL AND LEN(LTRIM(RTRIM([DescriptionEn]))) BETWEEN 1 AND 2000 AND LEN(LTRIM(RTRIM([Name]))) BETWEEN 1 AND 100 AND LEN(LTRIM(RTRIM([Description]))) BETWEEN 1 AND 2000 AND [Currency] IS NOT NULL AND DATALENGTH([Currency])=6 AND [Currency] COLLATE Latin1_General_100_BIN2 NOT LIKE ''%[^A-Z]%''));');
EXEC(N'ALTER TABLE dbo.FetureSubscriptions ADD CONSTRAINT CK_FetureSubscriptions_Free CHECK([IsDefaultFree]=0 OR ([IsConfigured]=1 AND [State]=1 AND [MonthlyPrice]=0 AND [QuarterlyPrice]=0 AND [AnnualPrice]=0 AND [MonthlyPromotionCredits]=0));');
EXEC(N'CREATE UNIQUE INDEX IX_FetureSubscriptions_IsDefaultFree ON dbo.FetureSubscriptions(IsDefaultFree) WHERE IsDefaultFree=1 AND State=1 AND IsConfigured=1;');
"); }
        protected override void Down(MigrationBuilder migrationBuilder)
        { migrationBuilder.Sql(@"DROP INDEX IX_FetureSubscriptions_IsDefaultFree ON dbo.FetureSubscriptions;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT CK_FetureSubscriptions_Limits;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT CK_FetureSubscriptions_Prices;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT CK_FetureSubscriptions_Configured;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT CK_FetureSubscriptions_Free;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_IsConfigured;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_State;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_IsDefaultFree;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_ActiveListingLimit;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_ListingDurationDays;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_MaxImages;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_TeamMembersLimit;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_MonthlyPromotionCredits;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_MonthlyPrice;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_QuarterlyPrice;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_AnnualPrice;
ALTER TABLE dbo.FetureSubscriptions DROP CONSTRAINT DF_FetureSubscriptions_TaxRate;
ALTER TABLE dbo.FetureSubscriptions DROP COLUMN [NameEn],[DescriptionEn],[IsConfigured],[State],[IsDefaultFree],[ActiveListingLimit],[ListingDurationDays],[MaxImages],[TeamMembersLimit],[MonthlyPromotionCredits],[MonthlyPrice],[QuarterlyPrice],[AnnualPrice],[TaxRate],[Currency];"); }
    }
}
