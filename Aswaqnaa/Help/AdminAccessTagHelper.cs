using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
namespace Aswaqnaa.Help
{
 [HtmlTargetElement("a"),HtmlTargetElement("form")]
 public class AdminAccessTagHelper:TagHelper
 {
  readonly AdminAccess access;public AdminAccessTagHelper(AdminAccess access){this.access=access;}
  public override int Order=>int.MaxValue;
  [HtmlAttributeNotBound,ViewContext]public ViewContext ViewContext{get;set;}
  public override void Process(TagHelperContext context,TagHelperOutput output){
   var user=ViewContext.HttpContext.User;if((!user.IsInRole("Admin")&&!user.IsInRole("Supervisor"))||access.Primary(user))return;
   var attribute=output.TagName=="a"?"href":"action";var url=output.Attributes[attribute]?.Value?.ToString();
   if(string.IsNullOrEmpty(url)||!url.StartsWith("/"))return;var parts=url.Split('?', '#')[0].Split('/',StringSplitOptions.RemoveEmptyEntries);
   var admin=parts.FirstOrDefault()=="Admin";if(!admin&&parts.FirstOrDefault()!="UserRequest")return;
   var c=admin?parts.ElementAtOrDefault(1):"UserRequest";var a=parts.ElementAtOrDefault(admin?2:1)??"Index";
   if(c=="Login"||(c=="Home"&&new[]{"Error","AccessDenied","Privacy"}.Contains(a))||(c=="User"&&new[]{"UserProfile","EditUserProfile","ChangePassword"}.Contains(a))||c=="SavedOrders")return;
   var s=AdminAccess.Section(c,a);var post=output.TagName=="form"&&output.Attributes["method"]?.Value?.ToString().ToLowerInvariant()!="get";
   var op=c=="ClientDocumentReview"&&a=="Details"&&post?"approve":AdminAccess.Operation(a,post);
   if(s==null||!access.Can(user,s+".view")||!access.Can(user,s+"."+op))output.SuppressOutput();
  }
 }
}