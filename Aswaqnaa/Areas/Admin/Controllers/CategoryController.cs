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
    public class CategoryController : Controller
    {
        private readonly IRepository<Categories> categories;
        private readonly IRepository<Industries> industries;
        private readonly IWebHostEnvironment hostingEnvironment;

        [Obsolete]
        public CategoryController(IRepository<Categories> Categories, IRepository<Industries> Industries,
            IWebHostEnvironment hostingEnvironment)
        {
            categories = Categories;
            industries = Industries;
            this.hostingEnvironment = hostingEnvironment;
        }
        public IActionResult Index()
        {
            var Categories = categories.List();
            return View(Categories);
        }
        public IActionResult Details(int id)
        {
            var Category = categories.Find(id);
            if (Category != null)
            {
                return View(Category);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            } 
        }
        public IActionResult Create()
        {
             ViewBag.Industries = industries.List();
            return View();
        }
        [HttpPost]
        public IActionResult Create(CategoryCreateViewModel CategoryModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string unqiueImageName = UploadImage(CategoryModel);
                    Categories Category = new Categories
                    {
                        Name = CategoryModel.Name,
                        IndustryId = CategoryModel.IndustryId,
                        Image = unqiueImageName,
                        State = (bool)CategoryModel.State,
                        Desc = CategoryModel.Desc

                    };
                    categories.Add(Category);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                catch(Exception)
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
            var Category = categories.Find(id);
            ViewBag.Industries = industries.List();
            if (Category != null)
            {
                CategoryEditViewModel CategoryEditViewModel = new CategoryEditViewModel
                {
                    Id = Category.Id,
                    Name = Category.Name,
                    IndustryId = Category.IndustryId,
                    ExistingImagePath = Category.Image,
                    State = Category.State,
                    Desc = Category.Desc,
                };
                return View(CategoryEditViewModel);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CategoryEditViewModel CategoryModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Category = categories.Find(CategoryModel.Id);
                    Category.Name = CategoryModel.Name;
                    Category.IndustryId = CategoryModel.IndustryId;
                    Category.State = (bool)CategoryModel.State;
                    Category.Desc = CategoryModel.Desc;
                    if (CategoryModel.Image != null)
                    {
                        // Never delete a filename supplied by the form; legacy image cleanup is separate.

                        Category.Image = UploadImage(CategoryModel);
                    }
                    categories.Update(Category);
                    return RedirectToAction("Details", new { id = Category.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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

        private string UploadImage(CategoryCreateViewModel CategoryModel)
        {
            if(CategoryModel.Image==null)return null;
            var storage=Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Aswaqnaa.Help.ListingImageStorage>(HttpContext.RequestServices);
            storage.Validate(new[]{CategoryModel.Image});return storage.Save(CategoryModel.Image);
        }

        public IActionResult Delete(int id)
        {
            var Category = categories.Find(id);
            if (Category != null)
            {
                return View(Category);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Categories Category)
        {
            try
            {
                categories.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch(Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }
            
        }
    }
}