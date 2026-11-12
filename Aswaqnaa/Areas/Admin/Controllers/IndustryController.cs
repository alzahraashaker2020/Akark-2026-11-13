using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AswaqnaBLL.Repository;
using Microsoft.AspNetCore.Mvc;
using AswaqnaBLL.IRepository;
using AswaqnaBLL.Repository;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Aswaqnaa.Extensions.Alerts;
using Microsoft.AspNetCore.Authorization;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class IndustryController : Controller
    {
        private readonly IRepository<Industries> industries;

        public IndustryController(IRepository<Industries> Industries)
        {
            industries = Industries;
        }
        public IActionResult Index()
        {
            var Industries = industries.List();
            return View(Industries);
        }
        public IActionResult Details(int id)
        {
            var Industry = industries.Find(id);
            if (Industry != null)
            {
                return View(Industry);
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
        [ValidateAntiForgeryToken]
        public IActionResult Create(Industries Industry)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    industries.Add(Industry);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                catch(Exception ) {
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
            var Industry = industries.Find(id);
            if (Industry != null)
            {
                return View(Industry);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
       
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Industries Industry)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    industries.Update(Industry);
                    return RedirectToAction("Details", new { id = Industry.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
                }
                catch(Exception )
                {
                    return RedirectToAction("Edit").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
                }
            }
            else
            {
                return RedirectToAction("Edit").WithDanger("خطأ !!", " لم يتم التعديل");
            }
            
        }

        public IActionResult Delete(int id)
        { 
            var Industry = industries.Find(id);
            if(Industry != null)
            {
                return View(Industry);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id,Industries Industry)
        {
            try
            {
                industries.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch(Exception)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }
            
        }
    }
}