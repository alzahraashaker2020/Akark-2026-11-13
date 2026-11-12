using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations{
 [DbContext(typeof(AswaknaContext)),Migration("20261111150000_SiteContactSettings")]
 public class SiteContactSettingsMigration:Migration{
  protected override void Up(MigrationBuilder m){
   m.CreateTable(name:"SiteContactSettings",columns:t=>new{
    Id=t.Column<int>(nullable:false),Email=t.Column<string>(maxLength:200,nullable:true),WhatsAppNumber=t.Column<string>(maxLength:32,nullable:true),
    FacebookUrl=t.Column<string>(maxLength:1000,nullable:true),
    InstagramUrl=t.Column<string>(maxLength:1000,nullable:true),
    TikTokUrl=t.Column<string>(maxLength:1000,nullable:true),
    YouTubeUrl=t.Column<string>(maxLength:1000,nullable:true),
    LinkedInUrl=t.Column<string>(maxLength:1000,nullable:true),
    XUrl=t.Column<string>(maxLength:1000,nullable:true),
    State=t.Column<bool>(nullable:false),RowVersion=t.Column<byte[]>(type:"rowversion",rowVersion:true,nullable:false),UpdatedOn=t.Column<System.DateTime>(nullable:false),UpdatedByUserId=t.Column<int>(nullable:true)
   },constraints:t=>{t.PrimaryKey("PK_SiteContactSettings",s=>s.Id);t.CheckConstraint("CK_SiteContactSettings_Singleton","[Id] = 1");});
   m.Sql("INSERT dbo.SiteContactSettings(Id,Email,State,UpdatedOn) VALUES(1,N'info@betterfuture-eg.com',1,SYSUTCDATETIME())");
  }
  protected override void Down(MigrationBuilder m){m.DropTable("SiteContactSettings");}
 }
}