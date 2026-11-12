SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 IF DB_NAME() <> N'AkarakDB250221' THROW 51000,'Unexpected database.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261101200000_ClientDocumentUploads')
 BEGIN
  IF OBJECT_ID(N'dbo.ClientDocuments') IS NOT NULL OR OBJECT_ID(N'dbo.ClientDocumentFiles') IS NOT NULL THROW 51001,'Tables exist without migration; inspect first.',1;
  CREATE TABLE dbo.ClientDocuments (
   Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientDocuments PRIMARY KEY,
   ClientId int NOT NULL,
   ClientTypeDocumentId int NOT NULL,
   SubmittedByUserId int NOT NULL,
   Version int NOT NULL,
   Status int NOT NULL,
   MinFiles int NOT NULL,
   MaxFiles int NOT NULL,
   MaxFileSizeMB int NOT NULL,
   AllowImages bit NOT NULL,
   AllowPdf bit NOT NULL,
   RequireExpiryDate bit NOT NULL,
   SubmittedOn datetime2 NOT NULL, ExpiryDate date NULL, ReviewedByUserId int NULL,
   ReviewedOn datetime2 NULL, ReviewNote nvarchar(1000) NULL, RowVersion rowversion NULL,
   CONSTRAINT FK_ClientDocuments_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(Id),
   CONSTRAINT FK_ClientDocuments_ClientTypeDocuments_ClientTypeDocumentId FOREIGN KEY(ClientTypeDocumentId) REFERENCES dbo.ClientTypeDocuments(Id),
   CONSTRAINT FK_ClientDocuments_AppUsers_SubmittedByUserId FOREIGN KEY(SubmittedByUserId) REFERENCES dbo.AppUsers(Id),
   CONSTRAINT FK_ClientDocuments_AppUsers_ReviewedByUserId FOREIGN KEY(ReviewedByUserId) REFERENCES dbo.AppUsers(Id),
   CONSTRAINT CK_ClientDocuments_Status CHECK([Status] IN (0,1,2)),
   CONSTRAINT CK_ClientDocuments_Version CHECK([Version] >= 1),
   CONSTRAINT CK_ClientDocuments_Files CHECK([MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50),
   CONSTRAINT CK_ClientDocuments_Size CHECK([MaxFileSizeMB] BETWEEN 1 AND 25),
   CONSTRAINT CK_ClientDocuments_Formats CHECK([AllowImages] = 1 OR [AllowPdf] = 1),
   CONSTRAINT CK_ClientDocuments_Review CHECK(([Status] = 0 AND [ReviewedByUserId] IS NULL AND [ReviewedOn] IS NULL) OR ([Status] IN (1,2) AND [ReviewedByUserId] IS NOT NULL AND [ReviewedOn] IS NOT NULL AND ([Status] = 1 OR ([ReviewNote] IS NOT NULL AND LEN(LTRIM(RTRIM([ReviewNote]))) > 0))))
  );
  CREATE UNIQUE INDEX IX_ClientDocuments_ClientId_ClientTypeDocumentId_Version ON dbo.ClientDocuments(ClientId,ClientTypeDocumentId,Version);
  CREATE INDEX IX_ClientDocuments_ClientTypeDocumentId ON dbo.ClientDocuments(ClientTypeDocumentId);
  CREATE INDEX IX_ClientDocuments_SubmittedByUserId ON dbo.ClientDocuments(SubmittedByUserId);
  CREATE INDEX IX_ClientDocuments_ReviewedByUserId ON dbo.ClientDocuments(ReviewedByUserId);
  CREATE TABLE dbo.ClientDocumentFiles (
   Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientDocumentFiles PRIMARY KEY,
   ClientDocumentId int NOT NULL, Length bigint NOT NULL,
   StorageName nvarchar(50) NOT NULL,
   OriginalName nvarchar(150) NOT NULL,
   ContentType nvarchar(100) NOT NULL,
   FileHash nvarchar(64) NOT NULL,
   CONSTRAINT FK_ClientDocumentFiles_ClientDocuments_ClientDocumentId FOREIGN KEY(ClientDocumentId) REFERENCES dbo.ClientDocuments(Id),
   CONSTRAINT CK_ClientDocumentFiles_Length CHECK([Length]>0 AND [Length]<=26214400)
  );
  CREATE INDEX IX_ClientDocumentFiles_ClientDocumentId ON dbo.ClientDocumentFiles(ClientDocumentId);
  CREATE UNIQUE INDEX IX_ClientDocumentFiles_StorageName ON dbo.ClientDocumentFiles(StorageName);
  INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261101200000_ClientDocumentUploads',N'5.0.3');
 END;
 COMMIT;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK;
 THROW;
END CATCH;
