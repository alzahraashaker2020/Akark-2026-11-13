SET XACT_ABORT ON;
IF DB_NAME()<>N'AkarakDB250221' THROW 51000,'Unexpected database.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261102010000_UserRequestInterests') THROW 51001,'Apply interest cycle migration first.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261102023000_GuestInterests')
BEGIN
 IF COL_LENGTH(N'dbo.UserRequests',N'GuestAccessHash') IS NOT NULL THROW 51002,'Partial guest schema detected.',1;
 BEGIN TRY
  BEGIN TRANSACTION;
SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
EXEC(N'DROP INDEX IX_UserRequests_UserId_OrderId ON dbo.UserRequests;');
EXEC(N'ALTER TABLE dbo.UserRequests ALTER COLUMN UserId int NULL;');
EXEC(N'ALTER TABLE dbo.UserRequestMessages ALTER COLUMN SenderId int NULL;');
EXEC(N'ALTER TABLE dbo.UserRequestEvents ALTER COLUMN ActorId int NULL;');
EXEC(N'ALTER TABLE dbo.UserRequests ADD ContactName nvarchar(100) NULL,ContactPhone nvarchar(24) NULL,ContactEmail nvarchar(254) NULL,ContactConsentOn datetime2 NULL,GuestAccessHash nvarchar(64) NULL;');
EXEC(N'CREATE UNIQUE INDEX IX_UserRequests_UserId_OrderId ON dbo.UserRequests(UserId,OrderId) WHERE IsInterest=1 AND OrderId IS NOT NULL AND UserId IS NOT NULL;');
EXEC(N'CREATE UNIQUE INDEX IX_UserRequests_GuestAccessHash_OrderId ON dbo.UserRequests(GuestAccessHash,OrderId) WHERE GuestAccessHash IS NOT NULL AND UserId IS NULL AND IsInterest=1 AND OrderId IS NOT NULL;');
EXEC(N'ALTER TABLE dbo.UserRequests ADD CONSTRAINT CK_UserRequests_Guest CHECK(UserId IS NOT NULL OR (IsInterest=1 AND ContactName IS NOT NULL AND ContactPhone IS NOT NULL AND ContactConsentOn IS NOT NULL AND GuestAccessHash IS NOT NULL));');
EXEC(N'ALTER TABLE dbo.UserRequestEvents DROP CONSTRAINT CK_UserRequestEvents_Type;');
EXEC(N'ALTER TABLE dbo.UserRequestEvents ADD CONSTRAINT CK_UserRequestEvents_Type CHECK(EventType IN (N''Created'',N''Contacted'',N''Closed'',N''Cancelled'',N''Reopened'',N''AccountLinked''));');
  INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261102023000_GuestInterests',N'5.0.3');
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
