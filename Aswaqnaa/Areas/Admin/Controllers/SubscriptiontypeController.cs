using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class SubscriptiontypeController : Controller
    {
        private readonly IRepository<Subscriptiontype> Subscriptiontype;
        private readonly AswaknaContext db;
        private readonly IRepository<Subscription> subscription;
        public SubscriptiontypeController(IRepository<Subscriptiontype> Subscriptiontype, AswaknaContext db, IRepository<Subscription> subscription)
        {
            this.Subscriptiontype = Subscriptiontype;
            this.db = db;
            this.subscription = subscription;
        }
        public IActionResult Index()

        {

            var governmentlist = Subscriptiontype.List().Join(db.Subscriptions, G => G.SubscriptionId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Subscriptionname = C.Name,
                SubscriptionId = G.SubscriptionId

            });
            List<SubscriptiontypeViewModel> GovList = new List<SubscriptiontypeViewModel>();
            foreach (var item in governmentlist)
            {
                GovList.Add(new SubscriptiontypeViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Subscriptionname = item.Subscriptionname,
                    SubscriptionId = item.SubscriptionId

                });
            }

            return View(GovList);
        }

        public IActionResult Details(int id)
        {
            var sub = db.Subscriptiontypes.Where(Q => Q.Id == id).Join(db.Subscriptions, G => G.SubscriptionId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Subscriptionname = C.Name,
                SubscriptionId = G.SubscriptionId

            }).FirstOrDefault();


            if (sub != null)
            {
                SubscriptiontypeViewModel subList = new SubscriptiontypeViewModel
                {
                    Id = sub.Id,
                    Name = sub.Name,
                    Subscriptionname = sub.Subscriptionname,
                    SubscriptionId = sub.SubscriptionId

                };
                return View(subList);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        public IActionResult Delete(int id)
        {
            var sub = db.Subscriptiontypes.Where(Q => Q.Id == id).Join(db.Subscriptions, G => G.SubscriptionId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Subscriptionname = C.Name,
                SubscriptionId = G.SubscriptionId

            }).FirstOrDefault();


            if (sub != null)
            {
                SubscriptiontypeViewModel subList = new SubscriptiontypeViewModel
                {
                    Id = sub.Id,
                    Name = sub.Name,
                    Subscriptionname = sub.Subscriptionname,
                    SubscriptionId = sub.SubscriptionId

                };
                return View(subList);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, GovernmentViewModel governmentViewModel)
        {
            try
            {
                Subscriptiontype.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

        public IActionResult Create()
        {
            ViewBag.Sub = subscription.List();
            return View();

        }
        [HttpPost]
        public IActionResult Create(SubscriptiontypeViewModel subscriptiontypeViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Subscriptiontype sub = new Subscriptiontype
                    {
                        Name = subscriptiontypeViewModel.Name,
                        SubscriptionId = subscriptiontypeViewModel.SubscriptionId

                    };
                    Subscriptiontype.Add(sub);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                catch (Exception)
                {
                    return RedirectToAction("Create").WithWarning("تحذير !!", "حدث خطأ اثناء الحفظ");
                }
            }
            else
            {
                return RedirectToAction("Create").WithDanger("خطأ !!", " لم يتم الحفظ");
            }

        }
        public IActionResult Edit(int id)
        {
            ViewBag.Sub = subscription.List();
          var sub=  Subscriptiontype.Find(id);
            if (sub != null)
            {
                SubscriptiontypeViewModel subscriptiontypeViewModel = new SubscriptiontypeViewModel
                {
                    Id = sub.Id,
                    Name = sub.Name,
                    SubscriptionId = sub.SubscriptionId
                };
                return View(subscriptiontypeViewModel);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Subscriptiontype subscriptiontypetol)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var sub = Subscriptiontype.Find(subscriptiontypetol.Id);
                    sub.Name = subscriptiontypetol.Name;
                    sub.SubscriptionId = subscriptiontypetol.SubscriptionId;
                    Subscriptiontype.Update(sub);
                    
                    return RedirectToAction("Details", new { id = sub.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
                }
                catch (Exception)
                {
                    return RedirectToAction("Edit").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
                }
            }
            else
            {
                return RedirectToAction("Edit").WithDanger("خطأ !!", " لم يتم التعديل");
            }
        }
    }
}
