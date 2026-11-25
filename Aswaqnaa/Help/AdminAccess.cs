using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
namespace Aswaqnaa.Help
{
 public record AdminPermissionSection(string Key,string Name,bool Supervisor);
 public class AdminAccess
 {
  readonly AswaknaContext db; AppUsers actor;bool loaded;
  public AdminAccess(AswaknaContext db){this.db=db;}
  public static AdminPermissionSection[] Sections=>new[]{
   new AdminPermissionSection("overview",Labels.WorkspaceOverview,true),new("listings",Labels.WorkspaceAllListings,true),new("merchants",Labels.WorkspaceMerchants,true),new("users",Labels.WorkspaceUsers,true),new("catalog",Labels.WorkspaceCatalog,true),new("locations",Labels.WorkspaceLocations,true),new("legacyrequests",Labels.WorkspaceRequests,true),new("interests",Labels.InterestTitle,false),new("documents",Labels.WorkspaceDocuments,false),new("packages",Labels.WorkspacePlans,false),new("history",Labels.OrderHistory,false),new("settings",Labels.ContactSettings,false)};
  public static string[] Operations=>new[]{"view","create","edit","delete","approve"};
  public static string OperationName(string op)=>op=="view"?Labels.PermissionView:op=="create"?Labels.PermissionCreate:op=="edit"?Labels.PermissionEdit:op=="delete"?Labels.PermissionDelete:Labels.PermissionApprove;
  public static bool Applies(string section,string op)=>section=="settings"?(op=="view"||op=="edit"):op=="view" || (section!="overview"&&section!="history" && (section=="documents"||section=="packages"|| (op!="approve" && ((section=="interests"||section=="legacyrequests")?op=="edit":(section=="merchants"||section=="users")?op!="create":true))));
  public static string[] Keys(int role)=>Sections.Where(s=>role==1||(role==4&&s.Supervisor)).SelectMany(s=>Operations.Select(o=>s.Key+"."+o)).ToArray();
  public AppUsers Actor(ClaimsPrincipal user){if(!loaded){loaded=true;if(int.TryParse(user.FindFirstValue(ClaimTypes.PrimarySid),out var id))actor=db.AppUsers.AsNoTracking().FirstOrDefault(u=>u.Id==id&&u.State==true&&(u.RoleId==1||u.RoleId==4));}return actor;}
  public bool Primary(ClaimsPrincipal user)=>Actor(user)?.RoleId==1&&Actor(user).IsPrimaryAdmin;
  public bool Can(ClaimsPrincipal user,string permission){var a=Actor(user);if(a==null)return false;if(a.IsPrimaryAdmin&&a.RoleId==1)return true;return Keys(a.RoleId??0).Contains(permission)&&("|"+(a.AdminPermissions??"")+"|").Contains("|"+permission+"|");}
  public static string Section(string controller,string action){
   if(controller=="AccountSupport")return "merchants";
   if(controller=="Advertising")return "packages";
   if(controller=="SiteContact")return "settings";
   if(controller=="Home")return "overview";
   if(controller=="Order")return "listings";
   if(controller=="User")return action.Contains("Client")?"merchants":"users";
   if(new[]{"ClientType","ClientUser","ClientUserRole"}.Contains(controller))return "merchants";
   if(new[]{"DocumentType","ClientTypeDocument","ClientDocumentReview"}.Contains(controller))return "documents";
   if(new[]{"FetureSubscription","ClientSubscription","ClientPackageRequest","PromotionProduct","OrderPromotion","Subscription","Subscriptiontype","FeatureClient"}.Contains(controller))return "packages";
   if(new[]{"Country","Governorates","Cites","Area"}.Contains(controller))return "locations";
   if(new[]{"Category","ProductOrService","Field","ProductField","ProductData","Industry","IndustryCategory","Feature","Offer","ClientProductData"}.Contains(controller))return "catalog";
   if(controller=="Request")return "legacyrequests";
   if(controller=="OrderHistory")return "history";
   if(controller=="UserRequest")return "interests";
   return null;
  }
  public static string Operation(string action,bool post){
   if(action.Contains("Delete")||action.Contains("Remove"))return "delete";
   if(action.Contains("Approve")||action.Contains("Reject")||action.Contains("Review"))return "approve";
   if(action.Contains("Create")||action.Contains("Add"))return "create";
   if(action.Contains("Edit")||action.Contains("Update")||action.Contains("Assign")||action.Contains("Pause")||action.Contains("Republish")||action.Contains("Cancel")||action.Contains("Activate"))return "edit";
   return post?"edit":"view";
  }
  public string Landing(ClaimsPrincipal user){foreach(var url in new[]{"/Admin/Home/Cpanel","/Admin/Order/Index","/Admin/User/GetClients","/Admin/User/GetEndUser","/Admin/Category/Index","/Admin/Governorates/Index","/Admin/Request/UserRequests","/UserRequest","/Admin/ClientDocumentReview/Index","/Admin/FetureSubscription/Index","/Admin/OrderHistory/Index","/Admin/SiteContact/Index"})if(Link(user,url))return url;return "/";}
  public string SafeReturn(ClaimsPrincipal user,string url){var path=url.StartsWith("~/")?url.Substring(1):url;if(path.StartsWith("/Admin",StringComparison.OrdinalIgnoreCase)||path.StartsWith("/UserRequest",StringComparison.OrdinalIgnoreCase))return Link(user,path)?url:Landing(user);return url;}
  public bool Link(ClaimsPrincipal user,string url){if(Primary(user))return true;var p=url.Split('?', '#')[0].Split('/',StringSplitOptions.RemoveEmptyEntries);var c=p.Length>1&&p[0]=="Admin"?p[1]:p.FirstOrDefault();var a=p.Length>2?p[2]:"Index";var s=Section(c,a);return s!=null&&Can(user,s+".view")&&Can(user,s+"."+Operation(a,false));}
 }
 public class AdminAccessFilter:IAsyncActionFilter,IOrderedFilter
 {
  public int Order=>-2000;readonly AdminAccess access;
  public AdminAccessFilter(AdminAccess access){this.access=access;}
  public async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next){
   var user=context.HttpContext.User;if(!user.IsInRole("Admin")&&!user.IsInRole("Supervisor")){await next();return;}
   var d=context.ActionDescriptor as ControllerActionDescriptor;var c=d?.ControllerName;var a=d?.ActionName;d.RouteValues.TryGetValue("area",out var area);
   if(c=="Login"||c=="Language"||c=="Notification"||c=="PropertyImage"||(c=="Home"&&(area!="Admin"||new[]{"AccessDenied","Error","Privacy"}.Contains(a)))||(c=="User"&&new[]{"UserProfile","EditUserProfile","ChangePassword"}.Contains(a))||c=="SavedOrders"){await next();return;}
   if(area!="Admin"&&c!="UserRequest"){await next();return;}
   if(c=="Administration"||c=="Supervisors"){if(!access.Primary(user)){context.Result=new ForbidResult();return;}await next();return;}
   if(access.Primary(user)){await next();return;}
   var s=AdminAccess.Section(c,a);var post=!Microsoft.AspNetCore.Http.HttpMethods.IsGet(context.HttpContext.Request.Method);
   var op=c=="ClientDocumentReview"&&a=="Details"&&post?"approve":AdminAccess.Operation(a,post);
   if(s==null||!access.Can(user,s+".view")||!access.Can(user,s+"."+op)){context.Result=new ForbidResult();return;}await next();
  }
 }
}