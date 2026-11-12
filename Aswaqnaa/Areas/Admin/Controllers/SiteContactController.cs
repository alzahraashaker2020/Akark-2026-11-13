using System;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Aswaqnaa.Areas.Admin.Controllers
{
 [Area("Admin"),Authorize(Roles="Admin"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
 public class SiteContactController:Controller
 {
  readonly AswaknaContext db;readonly ILogger<SiteContactController> logger;
  public SiteContactController(AswaknaContext db,ILogger<SiteContactController> logger){this.db=db;this.logger=logger;}
  public IActionResult Index()=>View(db.SiteContactSettings.AsNoTracking().Single(s=>s.Id==1));
  [HttpPost,ValidateAntiForgeryToken]
  public IActionResult Edit([Bind("Email,WhatsAppNumber,FacebookUrl,InstagramUrl,TikTokUrl,YouTubeUrl,LinkedInUrl,XUrl,State,RowVersion")]SiteContactSettings model)
  {
   model.Id=1;model.Email=model.Email?.Trim();
   model.WhatsAppNumber=Regex.Replace(model.WhatsAppNumber??"",@"[\s()\-]","").TrimStart('+');
   if(model.WhatsAppNumber.Length==0)model.WhatsAppNumber=null;
   else if(!Regex.IsMatch(model.WhatsAppNumber,@"^[1-9][0-9]{7,14}$"))ModelState.AddModelError(nameof(model.WhatsAppNumber),ValidationMessages.ContactPhoneInvalid);
   foreach(var property in typeof(SiteContactSettings).GetProperties().Where(p=>p.Name.EndsWith("Url"))){
    var value=((string)property.GetValue(model))?.Trim();if(string.IsNullOrEmpty(value)){property.SetValue(model,null);continue;}
    property.SetValue(model,value);
    if(!Uri.TryCreate(value,UriKind.Absolute,out var uri)||uri.Scheme!=Uri.UriSchemeHttps||!string.IsNullOrEmpty(uri.UserInfo)||string.IsNullOrEmpty(uri.Host))ModelState.AddModelError(property.Name,ValidationMessages.ContactUrlInvalid);
   }
   if(model.RowVersion?.Length!=8)ModelState.AddModelError("",ValidationMessages.AdminAccessStale);
   if(!ModelState.IsValid)return View("Index",model);
   var entity=db.SiteContactSettings.Single(s=>s.Id==1);
   db.Entry(entity).Property(s=>s.RowVersion).OriginalValue=model.RowVersion;
   entity.Email=model.Email;entity.WhatsAppNumber=model.WhatsAppNumber;entity.State=model.State;
   foreach(var property in typeof(SiteContactSettings).GetProperties().Where(p=>p.Name.EndsWith("Url")))property.SetValue(entity,property.GetValue(model));
   entity.UpdatedOn=DateTime.UtcNow;entity.UpdatedByUserId=int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id)?id:(int?)null;
   try{db.SaveChanges();TempData["ContactMessage"]=Messages.SavedSuccessfully;return RedirectToAction(nameof(Index));}
   catch(DbUpdateConcurrencyException){ModelState.AddModelError("",ValidationMessages.AdminAccessStale);return View("Index",model);}
   catch(Exception ex){logger.LogError(ex,"Could not save site contact settings");ModelState.AddModelError("",Messages.SaveFailed);return View("Index",model);}
  }
 }
}
