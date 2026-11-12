using Microsoft.EntityFrameworkCore;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin"),Microsoft.AspNetCore.Authorization.Authorize(Roles="User,Client,Admin,Supervisor")]
    public class SavedOrdersController: Controller
    {
        private readonly ISavedOrders savedorders;
        private readonly IRepository<Orders> orders;
        private readonly IRepository<ImageOrder> imageorder;

        public SavedOrdersController(ISavedOrders Savedorders, IRepository<Orders> orders, IRepository<ImageOrder> imageorder)
        {
            this.imageorder = imageorder;
            this.savedorders = Savedorders;
            this.orders = orders;
        }

     


       [HttpGet]
        public IActionResult MySavedOrders()
        {
            var CurrentUser = User.Claims.Where(c => c.Type == ClaimTypes.PrimarySid).Select(c => c.Value).SingleOrDefault();
            var userOrders = savedorders.MySavedOrders(int.Parse(CurrentUser)).ToList();
            return View(userOrders);
        }



        // GET: SavedOrdersController/Create
        //public ActionResult SaveOrder()
        //{
        //    return View();
        //}

        // POST: SavedOrdersController/Create
        [HttpPost]
        public IActionResult SaveOrder(int OrderID,int ClientID,string returnUrl,[Microsoft.AspNetCore.Mvc.FromServices]AswaqnaDAL.Models.AswaknaContext db)
        {
            var LoginUserId = int.Parse(User.Claims.Where(c => c.Type == ClaimTypes.PrimarySid)
                                             .Select(c => c.Value).SingleOrDefault());

            using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            var listing=new AswaqnaBLL.Repository.ClientSubscriptionRepository(db).VisibleOrders().FirstOrDefault(o=>o.Id==OrderID && o.AppUsers.State==true);
            if(listing==null)return NotFound();
            if(db.SavedOrders.Any(s=>s.UserId==LoginUserId && s.OrderId==OrderID))return RedirectToAction("SingleDetails", "Home", new { area = "", id = OrderID });
            ClientID=listing.ClientId ?? db.Clients.Where(c=>c.UserId==listing.User_Id && !c.DeleteState).Select(c=>c.Id).FirstOrDefault();
            if(ClientID==0)return NotFound();
                        var savedorder = new SavedOrder() { 
                        UserId=LoginUserId,
                        OrderId=OrderID,
                        clientId=ClientID,
                        savedon =DateTime.Now.Date,
                        IsSaved=true
                    };

            savedorders.Add(savedorder);
            transaction.Commit();

            if(Url.IsLocalUrl(returnUrl))return LocalRedirect(returnUrl);
            return RedirectToAction("SingleDetails", "Home", new { area = "", id = OrderID });

          
        }

        // POST: SavedOrdersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult unSaveOrder(int ID, string returnUrl = null)
        {
            var LoginUserId = int.Parse(User.Claims.Where(c => c.Type == ClaimTypes.PrimarySid)
                                           .Select(c => c.Value).SingleOrDefault());
            savedorders.Unsave(ID, LoginUserId);
            if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction("MySavedOrders");

       
        }
    }
}
