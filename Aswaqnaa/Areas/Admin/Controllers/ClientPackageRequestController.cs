using System;
using System.Linq;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin"),Authorize(Roles="Admin,Client"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class ClientPackageRequestController : Controller
    {
        private readonly AswaknaContext db;private readonly IClientPackageRequestRepository requests;private readonly IClientUserRepository users;private readonly ILogger<ClientPackageRequestController> logger;
        public ClientPackageRequestController(AswaknaContext db,IClientPackageRequestRepository requests,IClientUserRepository users,ILogger<ClientPackageRequestController> logger){this.db=db;this.requests=requests;this.users=users;this.logger=logger;}
        private int UserId=>int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id)?id:0;
        private int? OwnerClientId()=>users.Resolve(UserId)?.IsOwner==true?users.Resolve(UserId).Client.Id:(int?)null;
        public IActionResult Index(int page=1){var owner=OwnerClientId();if(!User.IsInRole("Admin") && !owner.HasValue)return NotFound();page=Math.Max(1,Math.Min(page,100000));var rows=requests.List(User.IsInRole("Admin")?null:owner).OrderByDescending(r=>r.Id).Skip((page-1)*25).Take(26).ToList();ViewBag.Page=page;ViewBag.HasNext=rows.Count>25;return View(rows.Take(25).ToList());}
        [Authorize(Roles="Client"),HttpGet]
        public IActionResult Create(int? planId=null){var id=OwnerClientId();if(!id.HasValue)return NotFound();var model=new ClientPackageRequestViewModel{PlanId=planId??0};Prepare(model,id.Value);if(!model.Plans.Any(p=>p.Id==model.PlanId))model.PlanId=0;return View(model);}
        [Authorize(Roles="Client"),HttpPost,ValidateAntiForgeryToken]
        public IActionResult Create([Bind("PlanId,BillingPeriodMonths,QuotedPrice,QuotedTax,QuotedCurrency,OperationKey")]ClientPackageRequestViewModel model)
        {
            var owner=OwnerClientId();if(!owner.HasValue)return NotFound();Prepare(model,owner.Value);
            if(!ModelState.IsValid)return View(model);
            try{var id=requests.Submit(UserId,model);TempData["PackageRequestMessage"]=Labels.PackageUpgradeSent;return RedirectToAction(nameof(Details),new{id});}
            catch(Exception ex){Failure(ex);return View(model);}
        }
        public IActionResult Details(int id){var owner=OwnerClientId();if(!User.IsInRole("Admin") && !owner.HasValue)return NotFound();var request=requests.List(User.IsInRole("Admin")?null:owner).FirstOrDefault(r=>r.Id==id);return request==null?(IActionResult)NotFound():View(request);}
        [Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken]
        public IActionResult Review([FromRoute]int id,string rowVersion,int decision,string note)
        {
            var request=requests.List().FirstOrDefault(r=>r.Id==id);if(request==null)return NotFound();
            try{byte[] version;try{version=Convert.FromBase64String(rowVersion??"");}catch(FormatException){throw new ValidationException(Labels.PackageUpgradeStatusChanged);}requests.Review(id,UserId,version,decision,note);TempData["PackageRequestMessage"]=decision==1?Labels.PackageUpgradeApproved:Labels.PackageUpgradeRejected;return RedirectToAction(nameof(Details),new{id});}
            catch(Exception ex){Failure(ex);return View("Details",request);}
        }
        private void Prepare(ClientPackageRequestViewModel model,int clientId){var current=db.CLientFeatureSubscriptions.Where(s=>s.CLientID==clientId && s.IsActive && s.IsManaged).Select(s=>(int?)s.FeatureSUbscriptionID).FirstOrDefault();var allowFree=db.Clients.Any(c=>c.Id==clientId && c.ClientType.AllowFreePlan);model.Plans=db.FetureSubscriptions.AsNoTracking().Where(p=>p.State && p.IsConfigured && p.Id!=current && (!p.IsDefaultFree || allowFree)).OrderBy(p=>p.MonthlyPrice).ToList();model.Pending=requests.List(clientId).FirstOrDefault(r=>r.Status==0);}
        private void Failure(Exception ex){logger.LogError(ex,"Package upgrade request failed.");ModelState.AddModelError(string.Empty,ex is ValidationException?ex.Message:ex is DbUpdateConcurrencyException?Labels.PackageUpgradeStatusChanged:Messages.SaveFailed);}
    }
}
