using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class ClientUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"IF EXISTS(SELECT 1 FROM dbo.Role WHERE Id=5 AND Name<>N'ClientUser') THROW 51002,'Role 5 is already used by another role.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.Role WHERE Id=5)
BEGIN
 IF COLUMNPROPERTY(OBJECT_ID('dbo.Role'),'Id','IsIdentity')=1 SET IDENTITY_INSERT dbo.Role ON;
 INSERT dbo.Role(Id,Name) VALUES(5,N'ClientUser');
 IF COLUMNPROPERTY(OBJECT_ID('dbo.Role'),'Id','IsIdentity')=1 SET IDENTITY_INSERT dbo.Role OFF;
END;
ALTER TABLE dbo.AppUsers ADD PasswordHash nvarchar(500) NULL;
CREATE TABLE dbo.ClientUserRoles (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientUserRoles PRIMARY KEY,
 Name nvarchar(100) NOT NULL, NameEn nvarchar(100) NOT NULL, State bit NOT NULL,
 CanManageUsers bit NOT NULL, CanManageOrders bit NOT NULL, CanManageDocuments bit NOT NULL,
 CONSTRAINT CK_ClientUserRoles_Name CHECK(LEN(LTRIM(RTRIM(Name)))>0),
 CONSTRAINT CK_ClientUserRoles_NameEn CHECK(LEN(LTRIM(RTRIM(NameEn)))>0)
);
CREATE UNIQUE INDEX IX_ClientUserRoles_Name ON dbo.ClientUserRoles(Name);
CREATE UNIQUE INDEX IX_ClientUserRoles_NameEn ON dbo.ClientUserRoles(NameEn);
SET IDENTITY_INSERT dbo.ClientUserRoles ON;
INSERT dbo.ClientUserRoles(Id,Name,NameEn,State,CanManageUsers,CanManageOrders,CanManageDocuments) VALUES(1,N'مدير',N'Manager',1,0,1,0);
INSERT dbo.ClientUserRoles(Id,Name,NameEn,State,CanManageUsers,CanManageOrders,CanManageDocuments) VALUES(2,N'مسؤول إعلانات',N'Listing editor',1,0,1,0);
INSERT dbo.ClientUserRoles(Id,Name,NameEn,State,CanManageUsers,CanManageOrders,CanManageDocuments) VALUES(3,N'مسؤول تواصل',N'Contact agent',1,0,0,0);
INSERT dbo.ClientUserRoles(Id,Name,NameEn,State,CanManageUsers,CanManageOrders,CanManageDocuments) VALUES(4,N'مشاهدة فقط',N'Viewer',1,0,0,0);
SET IDENTITY_INSERT dbo.ClientUserRoles OFF;
CREATE TABLE dbo.ClientUsers (
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ClientUsers PRIMARY KEY,
 ClientId int NOT NULL, UserId int NOT NULL, ClientUserRoleId int NOT NULL,
 NormalizedUserName nvarchar(50) NOT NULL, State bit NOT NULL, SessionVersion int NOT NULL,
 CreatedByUserId int NOT NULL, CreatedOn datetime2 NOT NULL, UpdatedByUserId int NULL, UpdatedOn datetime2 NULL, RowVersion rowversion NULL,
 CONSTRAINT FK_ClientUsers_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(id),
 CONSTRAINT FK_ClientUsers_AppUsers_UserId FOREIGN KEY(UserId) REFERENCES dbo.AppUsers(id),
 CONSTRAINT FK_ClientUsers_ClientUserRoles_ClientUserRoleId FOREIGN KEY(ClientUserRoleId) REFERENCES dbo.ClientUserRoles(Id),
 CONSTRAINT FK_ClientUsers_AppUsers_CreatedByUserId FOREIGN KEY(CreatedByUserId) REFERENCES dbo.AppUsers(id),
 CONSTRAINT FK_ClientUsers_AppUsers_UpdatedByUserId FOREIGN KEY(UpdatedByUserId) REFERENCES dbo.AppUsers(id),
 CONSTRAINT CK_ClientUsers_SessionVersion CHECK([SessionVersion] >= 1),
 CONSTRAINT CK_ClientUsers_NormalizedUserName CHECK(LEN(LTRIM(RTRIM([NormalizedUserName]))) BETWEEN 3 AND 50)
);
CREATE UNIQUE INDEX IX_ClientUsers_UserId ON dbo.ClientUsers(UserId);
CREATE UNIQUE INDEX IX_ClientUsers_NormalizedUserName ON dbo.ClientUsers(NormalizedUserName);
CREATE INDEX IX_ClientUsers_ClientId ON dbo.ClientUsers(ClientId);
CREATE INDEX IX_ClientUsers_ClientUserRoleId ON dbo.ClientUsers(ClientUserRoleId);
CREATE INDEX IX_ClientUsers_CreatedByUserId ON dbo.ClientUsers(CreatedByUserId);
CREATE INDEX IX_ClientUsers_UpdatedByUserId ON dbo.ClientUsers(UpdatedByUserId);
ALTER TABLE dbo.Orders ADD ClientId int NULL, CreatedByUserId int NULL, UpdatedByUserId int NULL, CreatedOn datetime2 NULL, UpdatedOn datetime2 NULL;
ALTER TABLE dbo.Orders ADD CONSTRAINT FK_Orders_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(id);
ALTER TABLE dbo.Orders ADD CONSTRAINT FK_Orders_AppUsers_CreatedByUserId FOREIGN KEY(CreatedByUserId) REFERENCES dbo.AppUsers(id);
ALTER TABLE dbo.Orders ADD CONSTRAINT FK_Orders_AppUsers_UpdatedByUserId FOREIGN KEY(UpdatedByUserId) REFERENCES dbo.AppUsers(id);
CREATE INDEX IX_Orders_ClientId ON dbo.Orders(ClientId);
CREATE INDEX IX_Orders_CreatedByUserId ON dbo.Orders(CreatedByUserId);
CREATE INDEX IX_Orders_UpdatedByUserId ON dbo.Orders(UpdatedByUserId);
EXEC(N'UPDATE o SET ClientId=c.id FROM dbo.Orders o INNER JOIN dbo.Clients c ON c.userID=o.User_Id WHERE o.ClientId IS NULL AND (SELECT COUNT(*) FROM dbo.Clients c2 WHERE c2.userID=o.User_Id)=1;');
");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP TABLE dbo.ClientUsers;
DROP TABLE dbo.ClientUserRoles;
ALTER TABLE dbo.Orders DROP CONSTRAINT FK_Orders_Clients_ClientId, FK_Orders_AppUsers_CreatedByUserId, FK_Orders_AppUsers_UpdatedByUserId;
DROP INDEX IX_Orders_ClientId ON dbo.Orders;
DROP INDEX IX_Orders_CreatedByUserId ON dbo.Orders;
DROP INDEX IX_Orders_UpdatedByUserId ON dbo.Orders;
ALTER TABLE dbo.Orders DROP COLUMN ClientId,CreatedByUserId,UpdatedByUserId,CreatedOn,UpdatedOn;
ALTER TABLE dbo.AppUsers DROP COLUMN PasswordHash;
DELETE dbo.Role WHERE Id=5 AND Name=N'ClientUser';");
        }
    }
}
