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
    public class FieldController : Controller
    {
        private readonly IRepository<Fields> fields;

        public FieldController(IRepository<Fields> Fields)
        {
            fields = Fields;
        }
        public IActionResult Index()
        {
            var Fields = fields.List();
            return View(Fields);
        }
        public IActionResult Details(int id)
        {
            var Field = fields.Find(id);
            if (Field != null)
            {
                return View(Field);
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
        public IActionResult Create(Fields Field)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    fields.Add(Field);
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
            var Field = fields.Find(id);
            if (Field != null)
            {
                return View(Field);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Fields Field)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    fields.Update(Field);
                    return RedirectToAction("Details", new { id = Field.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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

        public IActionResult Delete(int id)
        {
            var Field = fields.Find(id);
            if (Field != null)
            {
                return View(Field);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Fields Field)
        {
            try
            {
                fields.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }
    }
}