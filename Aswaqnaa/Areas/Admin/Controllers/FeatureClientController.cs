using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class FeatureClientController : Controller
    {
        private readonly IRepository<FeaturesClients> featuresClients;
        private readonly IRepository<Clients> clients;
        private readonly IRepository<Features> features;

        public FeatureClientController(IRepository<FeaturesClients> FeaturesClients , IRepository<Clients> Clients,
            IRepository<Features> Features)
        {
            featuresClients = FeaturesClients;
            clients = Clients;
            features = Features;
        }
        public IActionResult Index()
        {
            var FeaturesClients = featuresClients.List();
            return View(FeaturesClients);
        }

        public IActionResult Details(int id)
        {
            var FeatureClient = featuresClients.Find(id);
            if (FeatureClient != null)
            {
                return View(FeatureClient);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }

        public JsonResult GetSubscrPeriod(int FeatureId)
        {
           var feature= features.Find(FeatureId);
            return Json(new { SubcribeType=feature.SubscrType });
        }

        public IActionResult Create()
        {
            ViewBag.Clients = clients.List();
            ViewBag.Features = features.List();
            return View();
        }
        [HttpPost]
        public IActionResult Create(FeaturesClients  FeatureClient)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    featuresClients.Add(FeatureClient);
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

        public JsonResult GetRenewDate(int Period ,string Type,DateTime SubscrDate)
        {
            DateTime  RenewDate=new DateTime();
            if (Type == "يوم")
            {
                RenewDate=SubscrDate.AddDays(Period);
            }
            else if (Type == "اسبوع")
            {
                RenewDate = SubscrDate.AddDays(Period*7);
            }
            else if (Type == "شهر")
            {
                RenewDate = SubscrDate.AddMonths(Period);
            }
            
            return Json(new { RenewDate=RenewDate });
        }

        public JsonResult GetSubscrPrice(int FeatureId)
        {
            var feature = features.Find(FeatureId);
            return Json(new {SubscPrice= feature .SubscrPrice});
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Clients = clients.List();
            ViewBag.Features = features.List();

            Dictionary<int, string> PeriodDropdowmItems = new Dictionary<int, string>();
            var FeatureClient = featuresClients.Find(id);

            if (FeatureClient.Feature.SubscrType == "يوم")
            {
                for (var i = 1; i <= 30; i++)
                {
                    PeriodDropdowmItems.Add(i,i+" يوم");
                }
            }
            else if (FeatureClient.Feature.SubscrType == "اسبوع")
            {
                for (var i = 1; i <= 4; i++)
                {
                    PeriodDropdowmItems.Add(i, i + " اسبوع");
                }
            }
            else if (FeatureClient.Feature.SubscrType == "شهر")
            {
                for (var i = 1; i <= 12; i++)
                {
                    PeriodDropdowmItems.Add(i, i + " شهر");
                }
            }
            ViewBag.Period = PeriodDropdowmItems;

            if (FeatureClient != null)
            {
                return View(FeatureClient);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FeaturesClients FeatureClient)
        {
            try
            {
                featuresClients.Update(FeatureClient);
                return RedirectToAction("Details", new { id = FeatureClient.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
            }
            catch (Exception)
            {
                return RedirectToAction("Edit").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
            }

        }

        public IActionResult Delete(int id)
        {
            var FeatureClient = featuresClients.Find(id);
            if (FeatureClient != null)
            {
                return View(FeatureClient);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, FeaturesClients FeatureClient)
        {
            try
            {
                featuresClients.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }
    }
}
