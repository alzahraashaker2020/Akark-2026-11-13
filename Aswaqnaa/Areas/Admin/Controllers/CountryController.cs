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
    public class CountryController : Controller
    {
        private readonly IRepository<Countres> Country;
        public CountryController(IRepository<Countres> _Country)
        {
            this.Country = _Country;
        }


        public IActionResult Index()
        {
            var countres = Country.List();
            return View(countres);
        }

        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(Countres countres)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Countres Coun = new Countres
                    {
                        Name = countres.Name,
                    };
                    Country.Add(Coun);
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
      
        
        public IActionResult Details(int id)
        {
            var country = Country.Find(id);
            if (country != null)
            {
                return View(country);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }


        public IActionResult Edit(int id)
        {
            var count = Country.Find(id);

            if (count != null)
            {
                Countres CountrtModel = new Countres
                {
                    Id = count.Id,
                    Name = count.Name
                };

                return View(CountrtModel);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Countres countres)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var count = Country.Find(countres.Id);
                    count.Name = countres.Name;
                    Country.Update(count);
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



        public IActionResult Delete(int? id)
        {
            var country = Country.Find(int.Parse( id.ToString()));
            if (country != null)
            {
                return View(country);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
       
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                Country.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

   


    }
}
