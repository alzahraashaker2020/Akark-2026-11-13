using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
 [DbContext(typeof(AswaknaContext)),Migration("20261109190000_AdministrationAccess")]
 public class AdministrationAccess:Migration
 {
  protected override void Up(MigrationBuilder m){
   m.AddColumn<string>("NormalizedPhone","AppUsers",type:"nvarchar(16)",maxLength:16,nullable:true);
   m.AddColumn<string>("PhoneLoginKey","AppUsers",type:"nvarchar(32)",maxLength:32,nullable:true);
   m.AddColumn<string>("AdminPermissions","AppUsers",type:"nvarchar(4000)",maxLength:4000,nullable:true);
   m.AddColumn<bool>("IsPrimaryAdmin","AppUsers",type:"bit",nullable:false,defaultValue:false);
   m.Sql(@"IF (SELECT COUNT(*) FROM dbo.AppUsers WHERE roleID=1 AND state=1)<>1 THROW 51000,'Expected exactly one active administrator; choose the primary administrator before applying this migration.',1;
UPDATE dbo.AppUsers SET IsPrimaryAdmin=1 WHERE roleID=1 AND state=1;
UPDATE dbo.AppUsers SET AdminPermissions=N'overview.view|overview.create|overview.edit|overview.delete|overview.approve|listings.view|listings.create|listings.edit|listings.delete|listings.approve|merchants.view|merchants.create|merchants.edit|merchants.delete|merchants.approve|users.view|users.create|users.edit|users.delete|users.approve|catalog.view|catalog.create|catalog.edit|catalog.delete|catalog.approve|locations.view|locations.create|locations.edit|locations.delete|locations.approve|legacyrequests.view|legacyrequests.create|legacyrequests.edit|legacyrequests.delete|legacyrequests.approve|interests.view|interests.create|interests.edit|interests.delete|interests.approve|documents.view|documents.create|documents.edit|documents.delete|documents.approve|packages.view|packages.create|packages.edit|packages.delete|packages.approve|history.view|history.create|history.edit|history.delete|history.approve' WHERE roleID=1;
UPDATE dbo.AppUsers SET AdminPermissions=N'overview.view|overview.create|overview.edit|overview.delete|overview.approve|listings.view|listings.create|listings.edit|listings.delete|listings.approve|merchants.view|merchants.create|merchants.edit|merchants.delete|merchants.approve|users.view|users.create|users.edit|users.delete|users.approve|catalog.view|catalog.create|catalog.edit|catalog.delete|catalog.approve|locations.view|locations.create|locations.edit|locations.delete|locations.approve|legacyrequests.view|legacyrequests.create|legacyrequests.edit|legacyrequests.delete|legacyrequests.approve' WHERE roleID=4;
UPDATE dbo.AppUsers SET NormalizedPhone=CASE WHEN LEN(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE([phone],N'٠',N'0'),N'١',N'1'),N'٢',N'2'),N'٣',N'3'),N'٤',N'4'),N'٥',N'5'),N'٦',N'6'),N'٧',N'7'),N'٨',N'8'),N'٩',N'9'),N'۰',N'0'),N'۱',N'1'),N'۲',N'2'),N'۳',N'3'),N'۴',N'4'),N'۵',N'5'),N'۶',N'6'),N'۷',N'7'),N'۸',N'8'),N'۹',N'9'),N'+',N''),N' ',N''),N'-',N''),N'(',N''),N')',N''))<=16 THEN REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE([phone],N'٠',N'0'),N'١',N'1'),N'٢',N'2'),N'٣',N'3'),N'٤',N'4'),N'٥',N'5'),N'٦',N'6'),N'٧',N'7'),N'٨',N'8'),N'٩',N'9'),N'۰',N'0'),N'۱',N'1'),N'۲',N'2'),N'۳',N'3'),N'۴',N'4'),N'۵',N'5'),N'۶',N'6'),N'۷',N'7'),N'۸',N'8'),N'۹',N'9'),N'+',N''),N' ',N''),N'-',N''),N'(',N''),N')',N'') ELSE NULL END;
UPDATE dbo.AppUsers SET NormalizedPhone=SUBSTRING(NormalizedPhone,5,40) WHERE LEFT(NormalizedPhone,4)='0020';
UPDATE dbo.AppUsers SET NormalizedPhone=SUBSTRING(NormalizedPhone,3,40) WHERE LEN(NormalizedPhone)=12 AND LEFT(NormalizedPhone,2)='20';
UPDATE dbo.AppUsers SET NormalizedPhone='0'+NormalizedPhone WHERE LEN(NormalizedPhone)=10 AND LEFT(NormalizedPhone,1)='1';
UPDATE dbo.AppUsers SET NormalizedPhone=NULL WHERE LEN(NormalizedPhone)<>11 OR LEFT(NormalizedPhone,3) NOT IN ('010','011','012','015') OR NormalizedPhone COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%';
WITH phones AS (SELECT id,NormalizedPhone,CASE WHEN roleID=3 THEN 'user' ELSE 'merchant' END AS scope,COUNT(*) OVER(PARTITION BY NormalizedPhone,CASE WHEN roleID=3 THEN 'user' ELSE 'merchant' END) AS matches FROM dbo.AppUsers WHERE roleID IN (2,3,5) AND NormalizedPhone IS NOT NULL)
UPDATE u SET PhoneLoginKey=p.scope+':'+p.NormalizedPhone FROM dbo.AppUsers u INNER JOIN phones p ON p.id=u.id WHERE p.matches=1;
UPDATE dbo.AppUsers SET SecurityStamp=CONVERT(nvarchar(36),NEWID());");
   m.CreateIndex("IX_AppUsers_PhoneLoginKey","AppUsers","PhoneLoginKey",unique:true,filter:"[PhoneLoginKey] IS NOT NULL");
   m.CreateIndex("IX_AppUsers_NormalizedPhone_roleID","AppUsers",new[]{"NormalizedPhone","roleID"});
  }
  protected override void Down(MigrationBuilder m){m.DropIndex("IX_AppUsers_PhoneLoginKey","AppUsers");m.DropIndex("IX_AppUsers_NormalizedPhone_roleID","AppUsers");m.DropColumn("NormalizedPhone","AppUsers");m.DropColumn("PhoneLoginKey","AppUsers");m.DropColumn("AdminPermissions","AppUsers");m.DropColumn("IsPrimaryAdmin","AppUsers");}
 }
}