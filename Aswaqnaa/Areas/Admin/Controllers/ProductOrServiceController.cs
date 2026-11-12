using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class ProductOrServiceController : Controller
    {
        private readonly IRepository<ProductsOrServices> productsOrServices;
        private readonly IRepository<Categories> categories;
        [Obsolete]
        private readonly IWebHostEnvironment hostingEnvironment;

        [Obsolete]
        public ProductOrServiceController(IRepository<ProductsOrServices> ProductsOrServices, IRepository<Categories> Categories
            ,IWebHostEnvironment hostingEnvironment)
        {
            productsOrServices = ProductsOrServices;
            categories = Categories;
            this.hostingEnvironment = hostingEnvironment;
        }
        public IActionResult Index()
        {
            var prodsOrServs = productsOrServices.List();
            return View(prodsOrServs);
        }
        public IActionResult Details(int id)
        {
            var ProdOrServ = productsOrServices.Find(id);
            if (ProdOrServ != null)
            {
                return View(ProdOrServ);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
            
        }
        public IActionResult Create()
        {
            ViewBag.Categories = categories.List();
            return View();
        }
        [HttpPost]
        [Obsolete]
        public IActionResult Create(ProductOrServiceCreateViewModel ProdOrServModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string unqiueImageName = UploadImage(ProdOrServModel);
                    ProductsOrServices ProductOrService = new ProductsOrServices
                    {
                        Id = productsOrServices.MaxId() + 1,
                        Name = ProdOrServModel.Name,
                        //Code = ProdOrServModel.Code,
                        CategoryId =(int) ProdOrServModel.CategoryId,
                        Image = unqiueImageName,
                        State = (bool)ProdOrServModel.State,
                        Desc = ProdOrServModel.Desc

                    };

                    productsOrServices.Add(ProductOrService);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                catch(Exception )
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
            var ProdOrServ = productsOrServices.Find(id);
            if (ProdOrServ != null)
            {
                ProductorServiceEditViewModel productorServiceEditViewModel = new ProductorServiceEditViewModel
                {
                    Id = ProdOrServ.Id,
                    Name = ProdOrServ.Name,
                    //Code = ProdOrServ.Code,
                    CategoryId = ProdOrServ.CategoryId,
                    ExistingImagePath = ProdOrServ.Image,
                    State = ProdOrServ.State,
                    Desc = ProdOrServ.Desc,
                };
                ViewBag.Categories = categories.List();
                return View(productorServiceEditViewModel);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductorServiceEditViewModel ProdOrServModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var ProdOrServ = productsOrServices.Find(ProdOrServModel.Id);
                    ProdOrServ.Name = ProdOrServModel.Name;
                    //ProdOrServ.Code = ProdOrServModel.Code;
                    ProdOrServ.CategoryId =(int) ProdOrServModel.CategoryId;
                    ProdOrServ.State =(bool) ProdOrServModel.State;
                    ProdOrServ.Desc = ProdOrServModel.Desc;
                    if (ProdOrServModel.Image != null)
                    {
                        // Never delete a filename supplied by the form; legacy image cleanup is separate.

                        ProdOrServ.Image = UploadImage(ProdOrServModel);
                    }
                    productsOrServices.Update(ProdOrServ);
                    return RedirectToAction("Details", new { id = ProdOrServModel.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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

        private string UploadImage(ProductOrServiceCreateViewModel ProdOrServModel)
        {
            if(ProdOrServModel.Image==null)return null;
            var storage=Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Aswaqnaa.Help.ListingImageStorage>(HttpContext.RequestServices);
            storage.Validate(new[]{ProdOrServModel.Image});return storage.Save(ProdOrServModel.Image);
        }

        public IActionResult Delete(int id)
        {
            var ProdOrServ = productsOrServices.Find(id);
            if (ProdOrServ != null)
            {
                return View(ProdOrServ);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, ProductsOrServices ProdOrServ)
        {
            try
            {
                    productsOrServices.Delete(id);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
                
            }
            catch(Exception )
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }
            
        }

    }
}