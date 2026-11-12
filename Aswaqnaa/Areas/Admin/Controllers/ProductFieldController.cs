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
    public class ProductFieldController : Controller
    {
        private readonly IRepository<ProductFields> productFields;
        private readonly IRepository<ProductsOrServices> productsOrServices;
        private readonly IRepository<Fields> fields;

        public ProductFieldController(IRepository<ProductFields> ProductFields,IRepository<ProductsOrServices> ProductsOrServices,
            IRepository<Fields> Fields)
        {
            productFields = ProductFields;
            productsOrServices = ProductsOrServices;
            fields = Fields;
        }
        public IActionResult Index()
        {
            var ProductFields = productFields.List();
            return View(ProductFields);
            
        }
        public IActionResult Details(int id)
        {
            var ProductField = productFields.Find(id);
            if (ProductField != null)
            {
                return View(ProductField);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }

        public IActionResult Create()
        {
            ViewBag.ProductsOrServices = productsOrServices.List();
            ViewBag.Fields = fields.List();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductFields ProductField)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var ProductFields = productFields.List();
                    ProductFields ProductFieldCheck= ProductFields.Where(p => p.ProdOrServId == ProductField.ProdOrServId & p.FieldId == ProductField.FieldId).FirstOrDefault();
                    if (ProductFieldCheck != null)
                    {
                        return RedirectToAction("Create").WithDanger("خطأ !!", "هذا المنتج موجود بالفعل");
                    }
                    else
                    {
                        productFields.Add(ProductField);
                        return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                    }
                    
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
            var ProductField = productFields.Find(id);
            if (ProductField != null)
            {
                ViewBag.ProductsOrServices = productsOrServices.List();
                ViewBag.Fields = fields.List();
                return View(ProductField);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductFields ProductField)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    productFields.Update(ProductField);
                    return RedirectToAction("Details", new { id = ProductField.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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
            var ProductField = productFields.Find(id);
            if (ProductField != null)
            {
                return View(ProductField);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, ProductFields ProductField)
        {
            try
            {
                productFields.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }
    }
}