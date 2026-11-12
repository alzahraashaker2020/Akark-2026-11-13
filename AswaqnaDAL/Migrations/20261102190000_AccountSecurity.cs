using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations
{
    [DbContext(typeof(AswaknaContext))]
    [Migration("20261102190000_AccountSecurity")]
    public class AccountSecurity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {migrationBuilder.AddColumn<string>(name:"SecurityStamp",table:"AppUsers",type:"nvarchar(64)",maxLength:64,nullable:false,defaultValueSql:"CONVERT(nvarchar(36), NEWID())");}
        protected override void Down(MigrationBuilder migrationBuilder)
        {migrationBuilder.DropColumn(name:"SecurityStamp",table:"AppUsers");}
    }
}
