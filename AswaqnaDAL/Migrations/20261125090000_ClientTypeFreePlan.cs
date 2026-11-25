using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace AswaqnaDAL.Migrations {
[DbContext(typeof(AswaknaContext)),Migration("20261125090000_ClientTypeFreePlan")]
public class ClientTypeFreePlan:Migration {
protected override void Up(MigrationBuilder m){m.AddColumn<bool>(name:"AllowFreePlan",table:"ClientTypes",type:"bit",nullable:false,defaultValue:true);}
protected override void Down(MigrationBuilder m){m.DropColumn(name:"AllowFreePlan",table:"ClientTypes");}
}}
