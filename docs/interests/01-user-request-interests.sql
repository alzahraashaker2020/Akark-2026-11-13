SET XACT_ABORT ON;
IF DB_NAME()<>N'AkarakDB250221' THROW 51000,'Unexpected database.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261101233000_OrderPromotions') THROW 51001,'Apply previous package/promotion migration first.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId=N'20261102010000_UserRequestInterests')
BEGIN
 IF COL_LENGTH(N'dbo.UserRequests',N'IsInterest') IS NOT NULL OR OBJECT_ID(N'dbo.UserRequestMessages') IS NOT NULL THROW 51002,'Partial interest schema detected. Review before continuing.',1;
 BEGIN TRY
  BEGIN TRANSACTION;
SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
EXEC(N'ALTER TABLE dbo.ClientUserRoles ADD CanManageInterests bit NOT NULL CONSTRAINT DF_ClientUserRoles_CanManageInterests DEFAULT(0);
');
EXEC(N'ALTER TABLE dbo.UserRequests DROP CONSTRAINT FK_UserRequests_Orders_OrderId;
');
EXEC(N'ALTER TABLE dbo.UserRequests DROP CONSTRAINT FK_UserRequests_AppUsers_UserId;
');
EXEC(N'ALTER TABLE dbo.UserRequests DROP CONSTRAINT FK_UserRequests_Clients_ClientId;
');
EXEC(N'ALTER TABLE dbo.UserRequests ALTER COLUMN OrderId int NULL;
');
EXEC(N'ALTER TABLE dbo.UserRequests ADD IsInterest bit NOT NULL CONSTRAINT DF_UserRequests_IsInterest DEFAULT(0),InterestType int NULL,OrderTitle nvarchar(max) NULL,UpdatedOn datetime2 NULL,UserReadOn datetime2 NULL,ClientReadOn datetime2 NULL,RowVersion rowversion NOT NULL;
');
EXEC(N'ALTER TABLE dbo.UserRequests ADD CONSTRAINT FK_UserRequests_Orders_OrderId FOREIGN KEY(OrderId) REFERENCES dbo.Orders(Id) ON DELETE SET NULL;
');
EXEC(N'ALTER TABLE dbo.UserRequests ADD CONSTRAINT FK_UserRequests_AppUsers_UserId FOREIGN KEY(UserId) REFERENCES dbo.AppUsers(Id);
');
EXEC(N'ALTER TABLE dbo.UserRequests ADD CONSTRAINT FK_UserRequests_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(Id);
');
EXEC(N'UPDATE r SET OrderTitle=o.Title FROM dbo.UserRequests r INNER JOIN dbo.Orders o ON o.Id=r.OrderId;
');
EXEC(N'CREATE UNIQUE INDEX IX_UserRequests_UserId_OrderId ON dbo.UserRequests(UserId,OrderId) WHERE IsInterest=1 AND OrderId IS NOT NULL;
');
EXEC(N'CREATE INDEX IX_UserRequests_ClientId_IsInterest_State_UpdatedOn ON dbo.UserRequests(ClientId,IsInterest,State,UpdatedOn);
');
EXEC(N'ALTER TABLE dbo.UserRequests ADD CONSTRAINT CK_UserRequests_Interest CHECK(IsInterest=0 OR (InterestType IS NOT NULL AND InterestType IN (1,2) AND State BETWEEN 0 AND 3 AND OrderTitle IS NOT NULL AND UpdatedOn IS NOT NULL));
');
EXEC(N'CREATE TABLE dbo.UserRequestMessages(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserRequestMessages PRIMARY KEY,
 RequestId int NOT NULL,SenderId int NOT NULL,FromClient bit NOT NULL,Body nvarchar(2000) NOT NULL,SentOn datetime2 NOT NULL,ReadOn datetime2 NULL,OperationKey nvarchar(80) NOT NULL,
 CONSTRAINT FK_UserRequestMessages_UserRequests_RequestId FOREIGN KEY(RequestId) REFERENCES dbo.UserRequests(RequestId),
 CONSTRAINT FK_UserRequestMessages_AppUsers_SenderId FOREIGN KEY(SenderId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT CK_UserRequestMessages_Body CHECK(LEN(LTRIM(RTRIM(Body)))>0)
);
');
EXEC(N'CREATE UNIQUE INDEX IX_UserRequestMessages_OperationKey ON dbo.UserRequestMessages(OperationKey);
');
EXEC(N'CREATE INDEX IX_UserRequestMessages_RequestId_Id ON dbo.UserRequestMessages(RequestId,Id);
');
EXEC(N'CREATE INDEX IX_UserRequestMessages_SenderId ON dbo.UserRequestMessages(SenderId);
');
EXEC(N'CREATE TABLE dbo.UserRequestEvents(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserRequestEvents PRIMARY KEY,RequestId int NOT NULL,ActorId int NOT NULL,EventType nvarchar(30) NOT NULL,OccurredOn datetime2 NOT NULL,
 CONSTRAINT FK_UserRequestEvents_UserRequests_RequestId FOREIGN KEY(RequestId) REFERENCES dbo.UserRequests(RequestId),
 CONSTRAINT FK_UserRequestEvents_AppUsers_ActorId FOREIGN KEY(ActorId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT CK_UserRequestEvents_Type CHECK(EventType IN (N''Created'',N''Contacted'',N''Closed'',N''Cancelled'',N''Reopened''))
);
');
EXEC(N'CREATE INDEX IX_UserRequestEvents_RequestId_Id ON dbo.UserRequestEvents(RequestId,Id);
');
EXEC(N'CREATE INDEX IX_UserRequestEvents_ActorId ON dbo.UserRequestEvents(ActorId);
');
  INSERT dbo.__EFMigrationsHistory(MigrationId,ProductVersion) VALUES(N'20261102010000_UserRequestInterests',N'5.0.3');
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
