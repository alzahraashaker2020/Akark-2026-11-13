using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Client,ClientUser")]
    [ClientUserAccess]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class OrderPromotionController : Controller
    {
        private readonly AswaknaContext db;
        private readonly IClientSubscriptionRepository subscriptions;
        private readonly IClientUserRepository users;
        private readonly ILogger<OrderPromotionController> logger;
        public OrderPromotionController(AswaknaContext db,IClientSubscriptionRepository subscriptions,IClientUserRepository users,ILogger<OrderPromotionController> logger)
        {this.db=db;this.subscriptions=subscriptions;this.users=users;this.logger=logger;}
        private ClientUserContext Actor(int? clientId=null)
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id))return null;
            var actor=users.Resolve(id,User.IsInRole("Admin"),clientId);
            return actor==null || !actor.CanManagePromotions || (clientId.HasValue && actor.Client.Id!=clientId.Value)?null:actor;
        }
        private ClientUserContext OrderActor(int orderId)
        {var clientId=db.Orders.Where(o=>o.Id==orderId).Select(o=>o.ClientId).FirstOrDefault();return clientId.HasValue?Actor(clientId.Value):null;}
        public IActionResult Index(int? clientId,int page=1)
        {
            var rows=db.OrderPromotions.AsNoTracking().Include(p=>p.Client).ThenInclude(c=>c.User).Include(p=>p.Order).AsQueryable();
            if(!User.IsInRole("Admin") || clientId.HasValue)
            {var actor=Actor(clientId);if(actor==null)return Forbid();rows=rows.Where(p=>p.ClientId==actor.Client.Id);ViewBag.ClientId=actor.Client.Id;}
            var pageCount=Math.Max(1,(int)Math.Ceiling(rows.Count()/30d));page=Math.Min(Math.Max(page,1),pageCount);ViewBag.Page=page;ViewBag.PageCount=pageCount;
            ViewBag.VisibleIds=subscriptions.VisibleOrders().Select(o=>o.Id).ToHashSet();
            return View(rows.OrderByDescending(p=>p.Id).Skip((page-1)*30).Take(30).ToList());
        }
        public IActionResult Create(int orderId,int promotionProductId=0)
        {
            var actor=OrderActor(orderId);if(actor==null)return NotFound();
            try{return View(subscriptions.PromotionQuote(actor,orderId,promotionProductId));}
            catch(ValidationException ex){TempData["PackageMessage"]=ex.Message;return RedirectToAction("MyOrder","Order");}
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("OrderId,PromotionProductId,ExpectedCreditCost,ExpectedDurationDays,OperationKey")] OrderPromotionViewModel model)
        {
            var actor=OrderActor(model.OrderId);if(actor==null)return NotFound();
            if(!ModelState.IsValid){ModelState.AddModelError(string.Empty,ValidationMessages.PromotionRequestInvalid);return Requote(actor,model);}
            try
            {
                subscriptions.PromoteOrder(actor,model);TempData["PackageMessage"]=Messages.PromotionCreated;
                return RedirectToAction(nameof(Index),new{clientId=actor.Client.Id});
            }
            catch(Exception ex)
            {
                logger.LogError(ex,"Could not promote listing.");db.ChangeTracker.Clear();
                ModelState.AddModelError(string.Empty,ex is ValidationException?ex.Message:Messages.SaveFailed);return Requote(actor,model);
            }
        }
        private IActionResult Requote(ClientUserContext actor,OrderPromotionViewModel model)
        {
            var quote=subscriptions.PromotionQuote(actor,model.OrderId,model.PromotionProductId);
            // A changed product must be explicitly reviewed with fresh server terms and a new key.
            ModelState.Remove(nameof(model.ExpectedCreditCost));ModelState.Remove(nameof(model.ExpectedDurationDays));ModelState.Remove(nameof(model.OperationKey));
            return View("Create",quote);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Stop(int id)
        {
            var clientId=db.OrderPromotions.Where(p=>p.Id==id).Select(p=>(int?)p.ClientId).FirstOrDefault();
            var actor=clientId.HasValue?Actor(clientId):null;if(actor==null)return NotFound();
            try{subscriptions.StopPromotion(actor,id);TempData["PackageMessage"]=Messages.PromotionStopped;}
            catch(ValidationException ex){TempData["PackageMessage"]=ex.Message;}
            return RedirectToAction(nameof(Index),new{clientId=actor.Client.Id});
        }
    }
}
