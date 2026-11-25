using System;
using System.Linq;
using System.Security.Claims;
using AswaqnaDAL.ViewModels;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
namespace Aswaqnaa.Help {
public static class ListingViewCounter {
public static void Record(AswaknaContext db,HttpContext context,int orderId,int ownerId,int? clientId) {
 if(context.User.IsInRole("Admin")||context.User.IsInRole("Supervisor")||context.User.FindFirstValue(ClaimTypes.PrimarySid)==ownerId.ToString())return;
 if(context.Items["ClientUserContext"] is ClientUserContext actor && actor.Client.Id==clientId)return;
 if(context.User.IsInRole("ClientUser") && int.TryParse(context.User.FindFirstValue(ClaimTypes.PrimarySid),out var memberId) && db.ClientUsers.Any(m=>m.UserId==memberId && m.ClientId==clientId))return;
 var agent=context.Request.Headers["User-Agent"].ToString().ToLowerInvariant();
 if(string.IsNullOrWhiteSpace(agent)||new[]{"bot","crawler","spider","preview"}.Any(agent.Contains)||context.Request.Headers["Sec-Purpose"].ToString().Contains("prefetch")||context.Request.Headers["Purpose"].ToString().Contains("prefetch"))return;
 var key=context.Request.Cookies["bf_listing_visitor"];
 if(!Guid.TryParseExact(key,"N",out var visitor)){visitor=Guid.NewGuid();key=visitor.ToString("N");context.Response.Cookies.Append("bf_listing_visitor",key,new CookieOptions{HttpOnly=true,Secure=context.Request.IsHttps,SameSite=SameSiteMode.Lax,MaxAge=TimeSpan.FromDays(365),IsEssential=false});}
 var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
 var day=DateTime.UtcNow.Date;
 // The unique key and range lock prevent concurrent refreshes from counting twice.
 db.Database.ExecuteSqlInterpolated($@"INSERT dbo.ListingViews(OrderId,Day,VisitorKey)
 SELECT {orderId},{day},{hash} WHERE NOT EXISTS(SELECT 1 FROM dbo.ListingViews WITH(UPDLOCK,HOLDLOCK) WHERE OrderId={orderId} AND Day={day} AND VisitorKey={hash});");
}
}}
