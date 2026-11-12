using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class OfferController : Controller
    {
        private readonly IRepository<Offers> offers;
        private readonly IWebHostEnvironment hostingEnvironment;
        private readonly IRepository<ProductsOrServices> prodsOrServs;
        private readonly IRepository<Categories> categories;
        private readonly IClientRepository client;
        private readonly IRepository<AppUsers> appUsers;
        private readonly IRepository<Clients> clients;
        private readonly IProductDataRepository customProductData;
        private readonly IOffers offers2;

        public OfferController(IRepository<Offers> Offers, IWebHostEnvironment hostingEnvironment,
            IRepository<ProductsOrServices> ProdsOrServs,IRepository<Categories> Categories,
             IClientRepository Client, IRepository<AppUsers> AppUsers, IRepository<Clients> Clients,
             IProductDataRepository CustomProductData,IOffers offer2)
        {
            offers = Offers;
            this.hostingEnvironment = hostingEnvironment;
            prodsOrServs = ProdsOrServs;
            categories = Categories;
            client = Client;
            appUsers = AppUsers;
            clients = Clients;
            customProductData = CustomProductData;
            offers2 = offer2;
        }
        public IActionResult Index()
        {
            //get client id from session
            int client_id = int.Parse(HttpContext.Session.GetString("ClientID"));

            List<Offers> offerList = offers.FindList(client_id);
            return View(offerList);
        }

        public IActionResult Details(int id)
        {
            var offer = offers.Find(id);
            if (offer != null)
            {
                return View(offer);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }

        public JsonResult GetProdOrServ(int CategoryId)
        {
            List<ProductsOrServices> ProdOrServList;
            if (CategoryId != 0)
            {
                ProdOrServList = prodsOrServs.FindList(CategoryId);
            }
            else
            {
                ProdOrServList = prodsOrServs.List().ToList();
            }

            return Json(new SelectList(ProdOrServList, "Id", "Name"));
        }

        public IActionResult Create()
        {
            //get client id from session
            int client_id = int.Parse(HttpContext.Session.GetString("ClientID"));
            var Client = clients.Find(client_id);
            var Categories = categories.List().Where(c => c.IndustryId == Client.IndustryId).ToList();
            ViewBag.Categories = Categories;
            List<ProductsOrServices> ProductOrServiceList = new List<ProductsOrServices>();
            foreach (var cat in Categories)
            {
                var ProdsOrServs = prodsOrServs.List().Where(p => p.CategoryId == cat.Id).ToList();
                ProductOrServiceList.AddRange(ProdsOrServs);
            }
            ViewBag.ProdsOrServs = ProductOrServiceList;


            return View();
        }
        [HttpPost]
        [Obsolete]
        public IActionResult Create(OfferCreateViewModel OfferModel)
        {
            //get client id from session
            int client_id = int.Parse(HttpContext.Session.GetString("ClientID"));

            if (ModelState.IsValid)
            {
                try
                {

                    var _offer = offers2.checkClientOffer((int)client_id, (int)OfferModel.ProdOrServId);
                    if (_offer != null)
                    {
                        return RedirectToAction("Create").WithWarning("تحذير !!", "هذا المنتج مضاف له عرض بالفعل");

                    }

                    var productD = customProductData.FindProductsByServID_ClientID((int)OfferModel.ProdOrServId, client_id);
                    if(productD == null)
                    {
                        return RedirectToAction("Create").WithWarning("تحذير !!", "لا يمن اضافة عرض لهذا المنتج !!");
                    }
                    string unqiueImageName = UploadImage(OfferModel);
                    Offers offer = new Offers
                    {
                        ProdOrServId = (int)OfferModel.ProdOrServId,
                        ClientId= client_id,
                        Image = unqiueImageName,
                        DisplayDate = OfferModel.DisplayDate,
                        Desc = OfferModel.Desc

                    };

                    offers.Add(offer);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                catch (Exception ex)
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
            var offer = offers.Find(id);
            if (offer != null)
            {
               OfferEditViewModel offerEditViewModel = new OfferEditViewModel
               {
                    Id = offer.Id,
                    ProdOrServId = offer.ProdOrServId,
                    ClientId=offer.ClientId,
                    ExistingImagePath = offer.Image,
                    DisplayDate = offer.DisplayDate,
                    Desc = offer.Desc,
                };
                //get client id from session
                int client_id = int.Parse(HttpContext.Session.GetString("ClientID"));
                var Client = clients.Find(client_id);
                var Categories = categories.List().Where(c => c.IndustryId == Client.IndustryId).ToList();
                ViewBag.Categories = Categories;
                List<ProductsOrServices> ProductOrServiceList = new List<ProductsOrServices>();
                foreach (var cat in Categories)
                {
                    var ProdsOrServs = prodsOrServs.List().Where(p=>p.CategoryId == cat.Id).ToList();
                    ProductOrServiceList.AddRange(ProdsOrServs);
                }
                ViewBag.ProdsOrServs = ProductOrServiceList;
                return View(offerEditViewModel);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(OfferEditViewModel OffervModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var offer = offers.Find(OffervModel.Id);
                    offer.ProdOrServId = (int)OffervModel.ProdOrServId;
                    offer.ClientId = OffervModel.ClientId;
                    offer.DisplayDate= OffervModel.DisplayDate;
                    offer.Desc = OffervModel.Desc;
                    if (OffervModel.Photo != null)
                    {
                        // Never delete a filename supplied by the form; legacy image cleanup is separate.

                        offer.Image = UploadImage(OffervModel);
                    }
                    offers.Update(offer);
                    return RedirectToAction("Details", new { id = OffervModel.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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
        private string UploadImage(OfferCreateViewModel OffervModel)
        {
            if(OffervModel.Photo==null)return null;
            var storage=Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Aswaqnaa.Help.ListingImageStorage>(HttpContext.RequestServices);
            storage.Validate(new[]{OffervModel.Photo});return storage.Save(OffervModel.Photo);
        }
        public IActionResult Delete(int id)
        {
            var offer = offers.Find(id);
            if (offer != null)
            {
                return View(offer);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Offers offer)
        {
            try
            {
                offers.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");

            }
            catch (Exception)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

        public IActionResult ClientsOffers()
        {
            var OfferList = offers.List();
            return View(OfferList);
        }

        public IActionResult AdminEditOffer(int id)
        {
            var Offer = offers.Find(id);
            return View(Offer);
        }
        [HttpPost]
        public IActionResult AdminEditOffer(Offers Offer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    offers.Update(Offer);
                    return RedirectToAction("ClientsOffers").WithSuccess("احسنت !!", "تم التعديل بنجاح");
                }
                catch (Exception)
                {
                    return RedirectToAction("AdminEditOffer").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
                }
            }
            else
            {
                return RedirectToAction("AdminEditOffer").WithDanger("خطأ !!", " لم يتم التعديل");
            }
            
        }

    }
}