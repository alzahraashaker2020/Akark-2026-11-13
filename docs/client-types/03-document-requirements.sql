SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 IF DB_NAME() <> N'AkarakDB250221' THROW 51000, 'Unexpected database.', 1;
 IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261101190000_DocumentRequirements')
 BEGIN
  IF OBJECT_ID(N'dbo.DocumentTypes') IS NOT NULL OR OBJECT_ID(N'dbo.ClientTypeDocuments') IS NOT NULL THROW 51001, 'Tables exist without migration; inspect first.', 1;
  CREATE TABLE dbo.DocumentTypes (
   Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentTypes PRIMARY KEY,
   Name nvarchar(100) NOT NULL, NameEn nvarchar(100) NOT NULL, State bit NOT NULL,
   CONSTRAINT CK_DocumentTypes_Name CHECK(LEN(LTRIM(RTRIM(Name))) > 0),
   CONSTRAINT CK_DocumentTypes_NameEn CHECK(LEN(LTRIM(RTRIM(NameEn))) > 0)
  );
  CREATE UNIQUE INDEX IX_DocumentTypes_Name ON dbo.DocumentTypes(Name);
  CREATE UNIQUE INDEX IX_DocumentTypes_NameEn ON dbo.DocumentTypes(NameEn);
  CREATE TABLE dbo.ClientTypeDocuments (
   Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientTypeDocuments PRIMARY KEY,
   ClientTypeId int NOT NULL,
   DocumentTypeId int NOT NULL,
   MinFiles int NOT NULL,
   MaxFiles int NOT NULL,
   MaxFileSizeMB int NOT NULL,
   IsRequired bit NOT NULL,
   AllowImages bit NOT NULL,
   AllowPdf bit NOT NULL,
   RequireExpiryDate bit NOT NULL,
   State bit NOT NULL,
   CONSTRAINT FK_ClientTypeDocuments_ClientTypes_ClientTypeId FOREIGN KEY(ClientTypeId) REFERENCES dbo.ClientTypes(Id),
   CONSTRAINT FK_ClientTypeDocuments_DocumentTypes_DocumentTypeId FOREIGN KEY(DocumentTypeId) REFERENCES dbo.DocumentTypes(Id),
   CONSTRAINT CK_ClientTypeDocuments_Files CHECK([MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50),
   CONSTRAINT CK_ClientTypeDocuments_Size CHECK([MaxFileSizeMB] >= 1 AND [MaxFileSizeMB] <= 25),
   CONSTRAINT CK_ClientTypeDocuments_Formats CHECK([AllowImages] = 1 OR [AllowPdf] = 1)
  );
  CREATE UNIQUE INDEX IX_ClientTypeDocuments_ClientTypeId_DocumentTypeId ON dbo.ClientTypeDocuments(ClientTypeId,DocumentTypeId);
  CREATE INDEX IX_ClientTypeDocuments_DocumentTypeId ON dbo.ClientTypeDocuments(DocumentTypeId);
  INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261101190000_DocumentRequirements',N'5.0.3');
 END;
 COMMIT;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT > 0 ROLLBACK;
 THROW;
END CATCH;
