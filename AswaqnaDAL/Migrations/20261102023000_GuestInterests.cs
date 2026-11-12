using System;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    public partial class GuestInterests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder){migrationBuilder.Sql(@"SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
EXEC(N'DROP INDEX IX_UserRequests_UserId_OrderId ON dbo.UserRequests;');
EXEC(N'ALTER TABLE dbo.UserRequests ALTER COLUMN UserId int NULL;');
EXEC(N'ALTER TABLE dbo.UserRequestMessages ALTER COLUMN SenderId int NULL;');
EXEC(N'ALTER TABLE dbo.UserRequestEvents ALTER COLUMN ActorId int NULL;');
EXEC(N'ALTER TABLE dbo.UserRequests ADD ContactName nvarchar(100) NULL,ContactPhone nvarchar(24) NULL,ContactEmail nvarchar(254) NULL,ContactConsentOn datetime2 NULL,GuestAccessHash nvarchar(64) NULL;');
EXEC(N'CREATE UNIQUE INDEX IX_UserRequests_UserId_OrderId ON dbo.UserRequests(UserId,OrderId) WHERE IsInterest=1 AND OrderId IS NOT NULL AND UserId IS NOT NULL;');
EXEC(N'CREATE UNIQUE INDEX IX_UserRequests_GuestAccessHash_OrderId ON dbo.UserRequests(GuestAccessHash,OrderId) WHERE GuestAccessHash IS NOT NULL AND UserId IS NULL AND IsInterest=1 AND OrderId IS NOT NULL;');
EXEC(N'ALTER TABLE dbo.UserRequests ADD CONSTRAINT CK_UserRequests_Guest CHECK(UserId IS NOT NULL OR (IsInterest=1 AND ContactName IS NOT NULL AND ContactPhone IS NOT NULL AND ContactConsentOn IS NOT NULL AND GuestAccessHash IS NOT NULL));');
EXEC(N'ALTER TABLE dbo.UserRequestEvents DROP CONSTRAINT CK_UserRequestEvents_Type;');
EXEC(N'ALTER TABLE dbo.UserRequestEvents ADD CONSTRAINT CK_UserRequestEvents_Type CHECK(EventType IN (N''Created'',N''Contacted'',N''Closed'',N''Cancelled'',N''Reopened'',N''AccountLinked''));');");}
        protected override void Down(MigrationBuilder migrationBuilder){throw new NotSupportedException("Guest enquiries and their contact history must be preserved. Restore a verified backup for rollback.");}
    }
}
