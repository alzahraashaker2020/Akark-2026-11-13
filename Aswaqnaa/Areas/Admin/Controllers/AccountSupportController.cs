using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
namespace Aswaqnaa.Areas.Admin.Controllers {
[Area("Admin"),Authorize(Roles="Admin,Client"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class AccountSupportController:Controller {
readonly AswaknaContext db;public AccountSupportController(AswaknaContext db){this.db=db;}
int UserId=>int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id)?id:0;
public IActionResult Index(){var now=DateTime.UtcNow;var rows=db.Clients.AsNoTracking().Include(c=>c.User).Where(c=>!c.DeleteState&&c.User.State==true);if(User.IsInRole("Admin"))rows=rows.Where(c=>db.CLientFeatureSubscriptions.Any(s=>s.CLientID==c.Id&&s.IsManaged&&s.IsActive&&s.ProjectLimit>0&&s.EndDate>now));else rows=rows.Where(c=>c.UserId==UserId);
var list=rows.OrderBy(c=>c.Id).Take(200).ToList();ViewBag.Managers=db.AppUsers.AsNoTracking().Where(u=>u.RoleId==1&&u.State==true).Select(u=>new SelectListItem(u.RealName??u.UserName,u.Id.ToString())).ToList();ViewBag.SupportEmail=db.SiteContactSettings.Where(s=>s.Id==1&&s.State).Select(s=>s.Email).FirstOrDefault();return View(list);}
[Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken]
public IActionResult Assign(int clientId,int? managerId){var now=DateTime.UtcNow;var client=db.Clients.FirstOrDefault(c=>c.Id==clientId&&!c.DeleteState&&db.CLientFeatureSubscriptions.Any(s=>s.CLientID==c.Id&&s.IsManaged&&s.IsActive&&s.ProjectLimit>0&&s.EndDate>now));if(client==null)return NotFound();if(managerId.HasValue&&!db.AppUsers.Any(u=>u.Id==managerId&&u.RoleId==1&&u.State==true))return BadRequest(Labels.ServiceInvalid);client.AccountManagerUserId=managerId;db.SaveChanges();return RedirectToAction(nameof(Index));}
}}
