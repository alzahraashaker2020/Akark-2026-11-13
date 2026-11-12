using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Client")]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class ClientSubscriptionController : Controller
    {
        private readonly AswaknaContext db;
        private readonly IClientSubscriptionRepository subscriptions;
        private readonly IClientUserRepository users;
        private readonly IRepository<FetureSubscription> plans;
        private readonly ILogger<ClientSubscriptionController> logger;
        public ClientSubscriptionController(IClientSubscriptionRepository subscriptions,IClientUserRepository users,IRepository<FetureSubscription> plans,ILogger<ClientSubscriptionController> logger,AswaknaContext db)
        {this.db=db;this.subscriptions=subscriptions;this.users=users;this.plans=plans;this.logger=logger;}
        private ClientUserContext Actor(int? clientId)
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var userId))return null;
            var actor=users.Resolve(userId,User.IsInRole("Admin"),clientId);
            if(actor!=null && !actor.IsAdmin && clientId.HasValue && actor.Client.Id!=clientId)return null;
            return actor;
        }
        public IActionResult Index(int? clientId)
        {var actor=Actor(clientId);if(actor==null)return NotFound();return View(subscriptions.Summary(actor.Client.Id));}
        [Authorize(Roles="Admin")]
        public IActionResult Assign(int? clientId)
        {if(clientId.HasValue && Actor(clientId)==null)return NotFound();Prepare();return View(new ClientSubscriptionViewModel{ClientId=clientId??0});}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles="Admin")]
        public IActionResult Assign(ClientSubscriptionViewModel model)
        {
            var actor=Actor(model.ClientId);Prepare();if(actor==null)ModelState.AddModelError(nameof(model.ClientId),ValidationMessages.PackageMerchantInvalid);if(!ModelState.IsValid)return View(model);
            try{subscriptions.Assign(model.ClientId,model.FeatureSUbscriptionID,model.BillingPeriodMonths,actor.UserId,model.OperationKey);TempData["PackageMessage"]=Messages.PackageAssigned;return RedirectToAction(nameof(Index),new{clientId=model.ClientId});}
            catch(Exception ex){Failure(ex);return View(model);}
        }
        [Authorize(Roles="Admin")]
        public IActionResult AdjustCredits(int clientId)
        {if(Actor(clientId)==null)return NotFound();ViewBag.PackageSummary=subscriptions.Summary(clientId);return View(new PromotionCreditAdjustmentViewModel{ClientId=clientId});}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles="Admin")]
        public IActionResult AdjustCredits(PromotionCreditAdjustmentViewModel model)
        {
            var actor=Actor(model.ClientId);if(actor==null)return NotFound();ViewBag.PackageSummary=subscriptions.Summary(model.ClientId);if(!ModelState.IsValid)return View(model);
            try{subscriptions.AdjustCredits(model.ClientId,model.Delta,model.Note,actor.UserId,model.OperationKey);TempData["PackageMessage"]=Messages.CreditAdjusted;return RedirectToAction(nameof(Index),new{clientId=model.ClientId});}
            catch(Exception ex){Failure(ex);return View(model);}
        }
        private void Prepare(){ViewBag.PackagePlans=plans.List().Where(p=>p.IsConfigured && p.State).ToList();ViewBag.Clients=new SelectList(db.Clients.Where(c=>!c.DeleteState).Select(c=>new{c.Id,Name=c.User.UserName}).ToList(),"Id","Name");ViewBag.Plans=new SelectList(plans.List().Where(p=>p.IsConfigured && p.State),"Id",CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ar"?"Name":"NameEn");}
        private void Failure(Exception ex){logger.LogError(ex,"Could not update package or credits.");ModelState.AddModelError(string.Empty,ex is ValidationException?ex.Message:Messages.SaveFailed);}
    }
}
