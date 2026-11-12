using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    [NonController]
    public class ClientProductDataController : Controller
    {
        private readonly IRepository<ProductData> productData;
        private readonly IRepository<Categories> categories;
        private readonly IRepository<ProductsOrServices> productsOrservices;
        private readonly IRepository<ProductFields> productFields;
        private readonly IClientRepository client;
        private readonly IRepository<AppUsers> appUsers;
        private readonly IProductDataRepository productDataClientField;
        private readonly IRepository<Clients> clients;

        public ClientProductDataController(IRepository<ProductData> ProductData,
            IRepository<Categories> Categories, IRepository<ProductsOrServices> ProductsOrservices,
            IRepository<ProductFields> ProductFields, IClientRepository Client, IRepository<AppUsers> AppUsers,
            IProductDataRepository ProductDataClientField, IRepository<Clients> Clients)
        {
            productData = ProductData;
            categories = Categories;
            productsOrservices = ProductsOrservices;
            productFields = ProductFields;
            client = Client;
            appUsers = AppUsers;
            productDataClientField = ProductDataClientField;
            clients = Clients;
        }
            public IActionResult Index()
        {
            //get client id from session
            int client_id = 0;
            if (HttpContext.Session.GetString("ClientID") == null)
            {
                return RedirectToAction("Login", "Login").WithWarning("تحذير !!", "يجب تسجيل الدخول");
            }
            else
            {
                client_id = int.Parse(HttpContext.Session.GetString("ClientID"));
            }

            List<ProductData> productDataList= productData.FindList(client_id);
            List<ProductData> productDataLst =new List<ProductData>();
            List<int?> distinctProductIDs = productDataList.Select(o => o.ProdOrServId).Distinct().ToList();
                foreach(var item in distinctProductIDs)
                {
                ProductData product = productDataList.Where(p => p.ProdOrServId == item.Value).FirstOrDefault();
                productDataLst.Add(product);
                }
            return View(productDataLst);
        }

        public JsonResult GetProdOrServ(int CategoryId)
        {
            List<ProductsOrServices> ProdOrServList;
            if (CategoryId != 0)
            {
                 ProdOrServList = productsOrservices.FindList(CategoryId);
            }
            else
            {
                ProdOrServList=productsOrservices.List().ToList();
            }
            
            return Json(new SelectList(ProdOrServList, "Id","Name"));
        }

        public JsonResult GetProductData(int ProdOrServId)
        {
            ProductsOrServices ProdOrServ;
            if (ProdOrServId != 0)
            {
                ProdOrServ = productsOrservices.Find(ProdOrServId);
            }
            else
            {
                ProdOrServ = null;
            }
            List<ProductFields> ProductFieldsList = productFields.FindList(ProdOrServId);
            

            return Json(new { ProductOrService = ProdOrServ, ProductFields = ProductFieldsList });
        }

        
        public IActionResult Details(int id)
        {
            //get client id from session
            int client_id = 0;
            if (HttpContext.Session.GetString("ClientID") == null)
            {
                return RedirectToAction("Login", "Login").WithWarning("تحذير !!", "يجب تسجيل الدخول");
            }
            else
            {
                client_id = int.Parse(HttpContext.Session.GetString("ClientID"));
            }

            var ProdOrServ = productsOrservices.Find(id);
            List<ProductData> ClientProductDataList = productData.FindList(client_id);
            List<ProductData> ProductDataList= ClientProductDataList.Where(p => p.ProdOrServId == id).ToList();
            if (ProdOrServ != null)
            {
                ViewBag.ProductDataLst = ProductDataList;
                return View(ProdOrServ);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }

        

        public IActionResult Create()
        {
            int client_id = 0;
            if (HttpContext.Session.GetString("ClientID") == null)
            {
                return RedirectToAction("Login", "Login").WithWarning("تحذير !!", "يجب تسجيل الدخول");
            }
            else
            {
                client_id = int.Parse(HttpContext.Session.GetString("ClientID"));
                Clients clnt = clients.Find(client_id);
                if(clnt != null)
                {
                    ViewBag.Categories = categories.FindList(int.Parse(clnt.IndustryId.ToString()));
                }               
                //ViewBag.ProductsOrServices = productsOrservices.List();
                return View();
            }
            
        }
        [HttpPost]
        public IActionResult Create(int ProdOrServId,double[] FieldValues,int[] productFieldIds,bool State)
        {
            //get client id from session
            int client_id=0;
            if (HttpContext.Session.GetString("ClientID") == null)
            {
                return RedirectToAction("Login", "Login").WithWarning("تحذير !!", "يجب تسجيل الدخول");
            }
            else
            {
                client_id = int.Parse(HttpContext.Session.GetString("ClientID"));
            }
            

            try
            {
                
                for (int i=0;i< FieldValues.Length; i++)
                {
                    List<ProductData> ExistingProductData = productDataClientField.FindProductsByServID_ClientID_FieldID(ProdOrServId, client_id, productFieldIds[i]);
                    if(ExistingProductData.Count == 0 || ExistingProductData == null)
                    {
                        ProductData ProductData = new ProductData
                        {
                            ProdOrServId = ProdOrServId,
                            ClientId = client_id,
                            ProductFieldId = productFieldIds[i],
                            //Value = FieldValues[i],
                            //Date = DateTime.Today,
                            //State = State
                        };
                        productData.Add(ProductData);
                    }
                    else
                    {
                        return RedirectToAction("Index").WithWarning("تنبيه !!", "المنتج مضاف بالفعل !!");
                    }
                    
                }
               if(FieldValues.Length != 0)
                {
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                else
                {
                    return RedirectToAction("Index").WithInfo("ملحوظة !!", "لايمكن اضافه المنتج لانه ليس له حقول");
                }
                
            }
            catch (Exception )
            {
                return RedirectToAction("Create").WithWarning("تحذير !!", "حدث خطأ اثناء الحفظ");
            }
            
        }

        
        public IActionResult Edit(int id,int productId, double value)
        {
            try
            {
                ProductData product = productData.Find(id);
                //product.Value = value;
                productData.Update(product);
                return Json(new { ProductId = productId });
            }
            catch (Exception)
            {
                return RedirectToAction("Details").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
            }

        }

        
        public IActionResult Delete(int id)
        {
            //get client id from session
            int client_id = int.Parse(HttpContext.Session.GetString("ClientID"));

            var ProdOrServ = productsOrservices.Find(id);
            List<ProductData> ClientProductDataList = productData.FindList(client_id);
            List<ProductData> ProductDataList = ClientProductDataList.Where(p => p.ProdOrServId == id).ToList();
            if (ProdOrServ != null)
            {
                ViewBag.ProductDataLst = ProductDataList;
                return View(ProdOrServ);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, ProductData product)
        {
            try
            {
                productData.DeleteList(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }
        public IActionResult DeleteProductData(int id)
        {
            productData.Delete(id);
            return RedirectToAction("index").WithSuccess("احسنت !!" ,"تم الحذف بنجاح");
        }
    }
}