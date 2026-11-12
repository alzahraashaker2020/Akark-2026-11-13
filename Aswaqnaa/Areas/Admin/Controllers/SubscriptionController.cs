using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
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
    public class SubscriptionController : Controller
    {


            private readonly IRepository<Subscription> sub;
            public SubscriptionController(IRepository<Subscription> sub)
            {
                this.sub = sub;
            }
            public IActionResult Index()
            {
                var countres = sub.List();
                return View(countres);
            }

            public IActionResult Details(int id)
            {
                var subs = sub.Find(id);
                if (subs != null)
                {
                    return View(subs);
                }
                else
                {
                    return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
                }
            }
            public IActionResult Delete(int id)
            {
                var subs = sub.Find(id);
                if (subs != null)
                {
                    return View(subs);
                }
                else
                {
                    return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
                }
            }
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Delete(int id, Subscription subscription)
            {
                try
                {
                    sub.Delete(id);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
                }
                catch (Exception ex)
                {
                    return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
                }

            }

            public IActionResult Create()
            {

                return View();
            }
            [HttpPost]
            public IActionResult Create(Subscription subscription)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        Subscription Newsub = new Subscription
                        {
                            Name = subscription.Name,
                        };
                        sub.Add(Newsub);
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
                var subs = sub.Find(id);

                if (subs != null)
                {
                    Subscription subscription = new Subscription
                    {
                        Id = subs.Id,
                        Name = subs.Name
                    };

                    return View(subscription);
                }
                else
                {
                    return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
                }
            }
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(Subscription subscription)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        var count = sub.Find(subscription.Id);
                        count.Name = subscription.Name;
                        sub.Update(count);
                        return RedirectToAction("Details", new { id = count.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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
