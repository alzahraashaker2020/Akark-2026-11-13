using System;
using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.Security;
using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.Areas.Admin.Controllers
{
 [Area("Admin"),Authorize(Roles="Admin")]
 public class AdministrationController:Controller
 {
  readonly AswaknaContext db;public AdministrationController(AswaknaContext db){this.db=db;}
  public IActionResult Index(){ViewData["Title"]=Labels.AdminAccounts;return View(db.AppUsers.AsNoTracking().Where(u=>u.RoleId==1||u.RoleId==4).OrderByDescending(u=>u.IsPrimaryAdmin).ThenBy(u=>u.Id).ToList());}
  public IActionResult Create(){ViewData["Title"]=Labels.AdminAccessCreate;return View("Edit",new AdministrationViewModel());}
  public IActionResult Edit(int id){var u=db.AppUsers.AsNoTracking().FirstOrDefault(u=>u.Id==id&&(u.RoleId==1||u.RoleId==4));if(u==null)return NotFound();if(u.IsPrimaryAdmin)return RedirectToAction(nameof(Index));ViewData["Title"]=Labels.AdminAccounts;return View(new AdministrationViewModel{Id=u.Id,Version=u.SecurityStamp,UserName=u.UserName,Email=u.Email,Phone=u.Phone,RoleId=u.RoleId.Value,State=u.State==true,Permissions=(u.AdminPermissions??"").Split('|',StringSplitOptions.RemoveEmptyEntries).ToList()});}
  [HttpPost,ValidateAntiForgeryToken]
  public IActionResult Save(AdministrationViewModel model){
   ViewData["Title"]=Labels.AdminAccounts;
   if(model.RoleId!=1&&model.RoleId!=4)ModelState.AddModelError("",ValidationMessages.AdminAccessInvalid);
   model.Permissions??=new();if(model.Permissions.Any(p=>!AdminAccess.Keys(model.RoleId).Contains(p)))ModelState.AddModelError("",ValidationMessages.AdminAccessInvalid);
   if(model.Id==0&&string.IsNullOrEmpty(model.Password))ModelState.AddModelError(nameof(model.Password),ValidationMessages.PortalPasswordRequired);
   if(PhoneLogin.Normalize(model.Phone)==null)ModelState.AddModelError(nameof(model.Phone),ValidationMessages.MobileInvalid);
   if(!ModelState.IsValid)return View("Edit",model);
   foreach(var section in AdminAccess.Sections)if(model.Permissions.Any(p=>p.StartsWith(section.Key+"."))&&!model.Permissions.Contains(section.Key+".view"))model.Permissions.Add(section.Key+".view");
   using var tx=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
   var user=model.Id==0?new AppUsers():db.AppUsers.FirstOrDefault(u=>u.Id==model.Id&&(u.RoleId==1||u.RoleId==4));if(user==null)return NotFound();
   if(user.IsPrimaryAdmin){ModelState.AddModelError("",ValidationMessages.AdminAccessPrimary);return View("Edit",model);}
   if(model.Id!=0&&user.SecurityStamp!=model.Version){ModelState.AddModelError("",ValidationMessages.AdminAccessStale);return View("Edit",model);}
   if(db.AppUsers.Any(u=>u.Id!=model.Id&&u.UserName==model.UserName.Trim())){ModelState.AddModelError(nameof(model.UserName),ValidationMessages.PortalDuplicateUser);return View("Edit",model);}
   user.UserName=model.UserName.Trim();user.Email=model.Email.Trim();user.Phone=model.Phone.Trim();user.RoleId=model.RoleId;user.State=model.State;user.AdminPermissions=string.Join("|",model.Permissions.Distinct().OrderBy(p=>p));
   if(!string.IsNullOrEmpty(model.Password))AccountSecurity.SetPassword(user,model.Password);
   if(model.Id==0){user.SubscrDate=DateTime.UtcNow;db.AppUsers.Add(user);}
   try{db.SaveChanges();tx.Commit();TempData["AccountMessage"]=Messages.SavedSuccessfully;return RedirectToAction(nameof(Index));}
   catch(DbUpdateConcurrencyException){ModelState.AddModelError("",ValidationMessages.AdminAccessStale);return View("Edit",model);}
   catch(DbUpdateException){ModelState.AddModelError("",Messages.SaveFailed);return View("Edit",model);}
  }
  [HttpPost,ValidateAntiForgeryToken]
  public IActionResult CorrectPhone(int id,string phone,string version){
   using var tx=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
   var u=db.AppUsers.FirstOrDefault(u=>u.Id==id&&(u.RoleId==2||u.RoleId==3||u.RoleId==5));if(u==null)return NotFound();
   var number=PhoneLogin.Normalize(phone);var scope=PhoneLogin.Scope(u.RoleId);
   if(u.SecurityStamp!=version)TempData["PhoneError"]=ValidationMessages.AdminAccessStale;
   else if(number==null)TempData["PhoneError"]=ValidationMessages.MobileInvalid;
   else if(db.AppUsers.Any(x=>x.Id!=id&&x.NormalizedPhone==number&&(scope=="user"?x.RoleId==3:x.RoleId==2||x.RoleId==5)))TempData["PhoneError"]=ValidationMessages.MobileDuplicate;
   else{
    u.Phone=number;u.NormalizedPhone=number;u.PhoneLoginKey=scope+":"+number;u.SecurityStamp=Guid.NewGuid().ToString("N");
    try{db.SaveChanges();tx.Commit();TempData["AccountMessage"]=Messages.SavedSuccessfully;}
    catch(DbUpdateConcurrencyException){TempData["PhoneError"]=ValidationMessages.AdminAccessStale;}
    catch(DbUpdateException){TempData["PhoneError"]=Messages.SaveFailed;}
   }
   return RedirectToAction(nameof(PhoneConflicts));
  }
  public IActionResult PhoneConflicts(){ViewData["Title"]=Labels.AdminPhoneConflicts;return View(db.AppUsers.AsNoTracking().Where(u=>(u.RoleId==2||u.RoleId==3||u.RoleId==5)&&u.PhoneLoginKey==null).OrderBy(u=>u.Id).ToList());}
 }
}