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
