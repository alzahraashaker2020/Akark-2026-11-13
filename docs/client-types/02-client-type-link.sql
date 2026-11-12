SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 IF DB_NAME() <> N'AkarakDB250221' THROW 51000, 'Unexpected database.', 1;
 IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261101170000_ClientTypeLink')
 BEGIN
  IF COL_LENGTH('dbo.Clients','ClientTypeId') IS NOT NULL THROW 51001, 'Column exists without migration; inspect first.', 1;
  ALTER TABLE dbo.Clients ADD ClientTypeId int NULL;
  CREATE INDEX IX_Clients_ClientTypeId ON dbo.Clients(ClientTypeId);
  ALTER TABLE dbo.Clients ADD CONSTRAINT FK_Clients_ClientTypes_ClientTypeId FOREIGN KEY(ClientTypeId) REFERENCES dbo.ClientTypes(Id);
  INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261101170000_ClientTypeLink',N'5.0.3');
 END;
 COMMIT;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT > 0 ROLLBACK;
 THROW;
END CATCH;
