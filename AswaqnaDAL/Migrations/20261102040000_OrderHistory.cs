using System;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class OrderHistory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder){migrationBuilder.Sql(@"SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
EXEC(N'ALTER TABLE dbo.UserRequests ADD OriginalOrderId int NULL;
');
EXEC(N'ALTER TABLE dbo.OrderPromotions ADD OriginalOrderId int NULL;
');
EXEC(N'UPDATE dbo.UserRequests SET OriginalOrderId=OrderId WHERE OrderId IS NOT NULL;
');
EXEC(N'UPDATE dbo.OrderPromotions SET OriginalOrderId=OrderId WHERE OrderId IS NOT NULL;
');
EXEC(N'CREATE INDEX IX_UserRequests_OriginalOrderId ON dbo.UserRequests(OriginalOrderId);
');
EXEC(N'CREATE INDEX IX_OrderPromotions_OriginalOrderId ON dbo.OrderPromotions(OriginalOrderId);
');
EXEC(N'CREATE TABLE dbo.OrderHistories(
 Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderHistories PRIMARY KEY,
 OriginalOrderId int NOT NULL,OrderId int NULL,ClientId int NULL,OwnerUserId int NOT NULL,ActorUserId int NULL,
 [Action] nvarchar(30) NOT NULL,Source nvarchar(20) NOT NULL,OccurredOn datetime2 NOT NULL,OrderTitle nvarchar(max) NOT NULL,Price float NOT NULL,State bit NOT NULL,DateIn datetime2 NOT NULL,DateOut datetime2 NULL,ChangedFields nvarchar(500) NULL,
 CONSTRAINT FK_OrderHistories_Orders_OrderId FOREIGN KEY(OrderId) REFERENCES dbo.Orders(Id) ON DELETE SET NULL,
 CONSTRAINT FK_OrderHistories_Clients_ClientId FOREIGN KEY(ClientId) REFERENCES dbo.Clients(Id),
 CONSTRAINT FK_OrderHistories_AppUsers_OwnerUserId FOREIGN KEY(OwnerUserId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT FK_OrderHistories_AppUsers_ActorUserId FOREIGN KEY(ActorUserId) REFERENCES dbo.AppUsers(Id),
 CONSTRAINT CK_OrderHistories_Action CHECK([Action] IN (''Baseline'',''Created'',''Published'',''Paused'',''Republished'',''Updated'',''MediaUpdated'',''Deleted''))
);
');
EXEC(N'CREATE INDEX IX_OrderHistories_OriginalOrderId_Id ON dbo.OrderHistories(OriginalOrderId,Id);
');
EXEC(N'CREATE INDEX IX_OrderHistories_ClientId_OccurredOn ON dbo.OrderHistories(ClientId,OccurredOn);
');
EXEC(N'CREATE INDEX IX_OrderHistories_OrderId ON dbo.OrderHistories(OrderId);
');
EXEC(N'CREATE INDEX IX_OrderHistories_OwnerUserId ON dbo.OrderHistories(OwnerUserId);
');
EXEC(N'CREATE INDEX IX_OrderHistories_ActorUserId ON dbo.OrderHistories(ActorUserId);
');
EXEC(N'INSERT dbo.OrderHistories(OriginalOrderId,OrderId,ClientId,OwnerUserId,ActorUserId,[Action],Source,OccurredOn,OrderTitle,Price,State,DateIn,DateOut,ChangedFields)
SELECT Id,Id,ClientId,User_Id,NULL,N''Baseline'',N''Migration'',SYSUTCDATETIME(),COALESCE(Title,N''''),Value,State,DateIn,DateOut,NULL FROM dbo.Orders;
');");}
        protected override void Down(MigrationBuilder migrationBuilder){throw new NotSupportedException("Listing history must be retained. Restore a verified backup for rollback.");}
    }
}
