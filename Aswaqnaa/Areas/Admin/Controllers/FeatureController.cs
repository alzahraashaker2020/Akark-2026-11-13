using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AswaqnaDAL.Models;
using AswaqnaBLL.IRepository;
using Microsoft.AspNetCore.Mvc;
using Aswaqnaa.Extensions.Alerts;
using Microsoft.AspNetCore.Authorization;

namespace Aswaqnaa.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class FeatureController : Controller
    {
        private readonly IRepository<Features> features;

        public FeatureController(IRepository<Features> Features)
        {
            features = Features;
        }
        public IActionResult Index()
        {
            var Features = features.List();
            return View(Features);
        }

        public IActionResult Details(int id)
        {
            var Feature = features.Find(id);
            if (Feature != null)
            {
                return View(Feature);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Features Feature)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    features.Add(Feature);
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
            var Feature = features.Find(id);
            if (Feature != null)
            {
                return View(Feature);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Features Feature)
        {
            try
            {
                features.Update(Feature);
                return RedirectToAction("Details", new { id = Feature.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
            }
            catch (Exception)
            {
                return RedirectToAction("Edit").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
            }

        }

        public IActionResult Delete(int id)
        {
            var Feature = features.Find(id);
            if (Feature != null)
            {
                return View(Feature);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Features Feature)
        {
            try
            {
                features.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }
    }
}
