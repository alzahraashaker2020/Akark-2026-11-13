using System;
using System.Linq;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using AswaqnaDAL.Resources;
using AswaqnaBLL.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.Areas.Admin.Controllers {
[Area("Admin"),Authorize(Roles="Admin,Client"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public partial class AdvertisingController:Controller {
readonly AswaknaContext db;public AdvertisingController(AswaknaContext db){this.db=db;}
int UserId=>int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id)?id:0;
int? ClientId=>db.Clients.Where(c=>c.UserId==UserId&&!c.DeleteState).Select(c=>(int?)c.Id).FirstOrDefault();
IQueryable<AdvertisingRequest> Rows()=>db.AdvertisingRequests.Where(r=>User.IsInRole("Admin")||r.ClientId==ClientId);
public IActionResult Index(int page=1){ViewBag.Services=db.AdvertisingServices.AsNoTracking().OrderBy(s=>s.Id).ToList();page=Math.Clamp(page,1,100000);ViewBag.Page=page;var rows=Rows().AsNoTracking().OrderByDescending(r=>r.Id).Skip((page-1)*25).Take(26).ToList();ViewBag.Next=rows.Count>25;var clients=rows.Select(r=>r.ClientId).Distinct().ToList();ViewBag.ClientNames=db.Clients.AsNoTracking().Where(c=>clients.Contains(c.Id)).Select(c=>new{c.Id,Name=(c.User.RealName??c.User.UserName)+" · "+c.User.Phone}).ToDictionary(c=>c.Id,c=>c.Name);return View(rows.Take(25).ToList());}
[Authorize(Roles="Client")]public IActionResult Create(int serviceId){if(!ClientId.HasValue)return Forbid();var model=new AdvertisingRequestViewModel{ServiceId=serviceId};Prepare(model);model.QuotedPrice=model.Services.FirstOrDefault(s=>s.Id==serviceId)?.Price??0;return View(model);}
[Authorize(Roles="Client"),HttpPost,ValidateAntiForgeryToken]
public IActionResult Create([Bind("ServiceId,OrderId,AreaId,UseIncluded,StartsOn,Brief,QuotedPrice")]AdvertisingRequestViewModel model){Prepare(model);if(ModelState.IsValid)try{new AdvertisingRepository(db).Submit(UserId,model);TempData["AdvertisingMessage"]=Labels.ServiceSubmitted;return RedirectToAction(nameof(Index));}catch(ValidationException ex){ModelState.AddModelError("",ex.Message);}return View(model);}
void Prepare(AdvertisingRequestViewModel model){ViewBag.IncludedProjects=db.CLientFeatureSubscriptions.Where(s=>s.CLientID==ClientId&&s.IsManaged&&s.IsActive&&s.EndDate>DateTime.UtcNow).Select(s=>s.ProjectLimit).FirstOrDefault();ViewBag.Areas=db.Areaes.AsNoTracking().OrderBy(a=>a.Name).Select(a=>new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(a.Name,a.Id.ToString())).ToList();model.Services=db.AdvertisingServices.AsNoTracking().Where(s=>s.State).ToList();var client=ClientId;model.Orders=new ClientSubscriptionRepository(db).VisibleOrders().AsNoTracking().Where(o=>o.ClientId==client||(o.ClientId==null&&o.User_Id==UserId)).OrderByDescending(o=>o.Id).ToList();}
[Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken]
public IActionResult Review(int id,string version,int decision,bool paid,string note){try{new AdvertisingRepository(db).Review(id,UserId,Convert.FromBase64String(version??""),decision,paid,note);}catch(Exception ex)when(ex is ValidationException||ex is FormatException||ex is DbUpdateConcurrencyException){TempData["AdvertisingMessage"]=ex is ValidationException?ex.Message:Labels.PackageUpgradeStatusChanged;}return RedirectToAction(nameof(Index));}
[Authorize(Roles="Admin")]public IActionResult Edit(int id){var service=db.AdvertisingServices.Find(id);return service==null?NotFound():View(service);}
[Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken]
public IActionResult Edit(int id,[Bind("Id,Name,NameEn,Description,DescriptionEn,Price,DurationDays,State")]AdvertisingService model){var row=db.AdvertisingServices.Find(id);if(row==null||id!=model.Id)return NotFound();ModelState.Remove(nameof(model.Kind));if(!ModelState.IsValid)return View(model);row.Name=model.Name;row.NameEn=model.NameEn;row.Description=model.Description;row.DescriptionEn=model.DescriptionEn;row.Price=model.Price;row.DurationDays=model.DurationDays;row.State=model.State;db.SaveChanges();return RedirectToAction(nameof(Index));}
}}
