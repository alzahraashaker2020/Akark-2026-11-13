using AswaqnaBLL.Repository;
using System.Globalization;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Aswaqnaa.Extensions;
using Aswaqnaa.Extensions.Alerts;
using Aswaqnaa.Help;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Aswaqnaa.Controllers
{
    public partial class LoginController : Controller
    {
        private readonly ILoginRepository<AppUsers> loginUser;
        private readonly IRepository<AppUsers> users;
        private readonly IRepository<CLientFeatureSubscription> cLientFeatSubrep;
        private readonly IRepository<Industries> industries;
        private readonly IRepository<Clients> clients;
        private readonly IClientRepository client;
        private readonly IRepository<ClientType> clientTypes;
        private readonly IRepository<Subscription> feture;
        private readonly AswaknaContext db;
        private readonly IRepository<ProductsOrServices> productsOrservices;
        private readonly IRepository<ProductFields> productFields;

        public LoginController(ILoginRepository<AppUsers> LoginUser, IRepository<AppUsers> Users,IRepository<CLientFeatureSubscription> CLientFeatSubrep,
           IRepository<Industries> Industries, IRepository<Clients> Clients,IClientRepository Client, IRepository<Subscription> _feture, AswaknaContext db, IRepository<ProductsOrServices> productsOrservices, IRepository<ProductFields> productFields, IRepository<ClientType> clientTypes)
        {
            loginUser = LoginUser;
            users = Users;
            cLientFeatSubrep = CLientFeatSubrep;
            industries = Industries;
            clients = Clients;
            client = Client;
            this.clientTypes = clientTypes;
           this.feture = _feture;
            this.db = db;
            this.productsOrservices = productsOrservices;
            this.productFields = productFields;
        }
        public IActionResult CreatNewUser(int? interestId,[FromServices] GuestInterestAccess guest,[FromServices] IUserRequest requests)
        {
            var request=interestId.HasValue?requests.GuestInterest(guest.Visitor(HttpContext),interestId.Value):null;
            if(interestId.HasValue && request==null)return NotFound();
            ViewData["GuestInterestId"]=interestId;
            return View(new UserViewModel{Email=request?.ContactEmail,Phone=request?.ContactPhone});
        }
        [HttpPost,ValidateAntiForgeryToken]
        public IActionResult CreatNewUser([Bind("UserName,Email,Phone,Address,Password,ConfirmPassword")] UserViewModel model,int? interestId,[FromServices] GuestInterestAccess guest,[FromServices] IUserRequest requests)
        {
            var request=interestId.HasValue?requests.GuestInterest(guest.Visitor(HttpContext),interestId.Value):null;
            if(interestId.HasValue && request==null)return NotFound();
            ViewData["GuestInterestId"]=interestId;
            if(!ModelState.IsValid)return View(model);
            using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            try
            {
                var name=model.UserName.Trim();
                if(db.AppUsers.Any(u=>u.UserName.ToUpper()==name.ToUpper())){ModelState.AddModelError(nameof(model.UserName),ValidationMessages.PortalDuplicateUser);return View(model);}
                var user=new AppUsers{UserName=name,RealName=request?.ContactName,Email=model.Email.Trim(),Phone=model.Phone.Trim(),Address=model.Address,SubscrDate=DateTime.UtcNow.Date,RoleId=3,State=true,Password=Guid.NewGuid().ToString("N")};
                user.PasswordHash=new Microsoft.AspNetCore.Identity.PasswordHasher<AppUsers>().HashPassword(user,model.Password);
                db.AppUsers.Add(user);db.SaveChanges();
                if(request!=null)requests.ClaimGuestInterest(user.Id,request.RequestId,guest.Visitor(HttpContext));
                transaction.Commit();TempData["PortalMessage"]=Messages.PortalUserCreated;
                return RedirectToAction(nameof(Login),new{portal="user",returnUrl=request!=null?Url.Action("Details","UserRequest",new{id=request.RequestId}):Url.Action("Index","UserRequest")});
            }
            catch(Exception ex){ModelState.AddModelError(string.Empty,ex is System.ComponentModel.DataAnnotations.ValidationException?ex.Message:Messages.SaveFailed);return View(model);}
        }

        public IActionResult CreatNewClient(int? planId=null)
        {
            PrepareClientForm();
            ViewBag.feture = feture.List();
            var CurDate = DateTime.Today;
            ViewBag.CurrentDate = CurDate.Year + "-" + CurDate.Month + "-" + CurDate.Day;
            return View(new ClientViewModel{Id_FetureSubscription=planId.HasValue&&db.FetureSubscriptions.Any(p=>p.Id==planId&&p.IsConfigured&&p.State)?planId.Value:0,SubscrTypeByMonths=1});
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(110100480)]
        [RequestFormLimits(MultipartBodyLengthLimit=110100480)]
        public async Task<IActionResult> CreatNewClient(ClientViewModel ClientModel,[FromServices] ClientDocumentStorage documentStorage,[FromServices] AdvertiserImageStorage profileImages)
        {
            ClientModel.SubscrTypeByMonths = ClientModel.SubscrTypeByMonths ?? 1;
            PrepareClientForm(ClientModel.ClientTypeId,ClientModel.Documents);
            foreach(var key in ModelState.Keys.Where(k=>k.StartsWith("Documents[") && k.EndsWith(".ExpiryDate")).ToList())
                if(ModelState[key].Errors.Count>0){ModelState.Remove(key);ModelState.AddModelError(key,ValidationMessages.DocumentExpiryInvalid);}
            if (!ClientModel.ClientTypeId.HasValue || !clientTypes.List().Any(t => t.Id == ClientModel.ClientTypeId && t.State))
                ModelState.AddModelError(nameof(ClientModel.ClientTypeId), ValidationMessages.InvalidClientType);
            if (!db.FetureSubscriptions.Any(p => p.Id == ClientModel.Id_FetureSubscription && p.State && p.IsConfigured))
                ModelState.AddModelError(nameof(ClientModel.Id_FetureSubscription), ValidationMessages.PackageSelectionInvalid);
            if (db.FetureSubscriptions.Any(p=>p.Id==ClientModel.Id_FetureSubscription && p.IsDefaultFree) && !db.ClientTypes.Any(t=>t.Id==ClientModel.ClientTypeId && t.State && t.AllowFreePlan))
                ModelState.AddModelError(nameof(ClientModel.Id_FetureSubscription), Labels.FreePlanNotAllowed);
            try { profileImages.Validate(ClientModel.Image); }
            catch(System.ComponentModel.DataAnnotations.ValidationException ex) { ModelState.AddModelError(nameof(ClientModel.Image),ex.Message); }
            if (!ModelState.IsValid) return View(ClientModel);
            if (ModelState.IsValid)
            {
                var stagedDocuments=new List<ClientDocument>();
                string stagedImage=null;
                try
                {
                    using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                    stagedDocuments=await new MerchantRegistrationDocuments(db,documentStorage).Prepare(ClientModel.ClientTypeId.Value,ClientModel.Documents,HttpContext.RequestAborted);
                    if(ClientModel.Image!=null) stagedImage=profileImages.Save(ClientModel.Image);
                    AppUsers User = new AppUsers
                    {
                        UserName = ClientModel.UserName,
                        Image = stagedImage,
                        Email = ClientModel.Email,
                        Phone = ClientModel.Phone,
                        SubscrDate = DateTime.UtcNow.Date,
                        Password = ClientModel.Password,
                        ConfirmPassword = ClientModel.ConfirmPassword,
                        //Id_FetureSubscription = ClientModel.Id_FetureSubscription
                        
                    };
                    User.State = false;
                    //role_id for client
                    User.RoleId = 2;

                    users.Add(User);
                    Clients Client = new Clients
                    {
                        SubscrDate = DateTime.UtcNow.Date,
                        SubscrTypeByMonths = ClientModel.SubscrTypeByMonths,
                        RenewDate = DateTime.UtcNow.Date,
                        IndustryId = (int)ClientModel.IndustryId,
                        ClientTypeId = ClientModel.ClientTypeId,
                        UserId = User.Id,
                        DeleteState = false,
                       
                        
                    };
                    clients.Add(Client);

                    var subscription=new ClientSubscriptionRepository(db).Assign(Client.Id,ClientModel.Id_FetureSubscription,ClientModel.SubscrTypeByMonths??1,null,Guid.NewGuid().ToString("N"));
                    User.State=subscription.IsFreePlan;
                    foreach(var document in stagedDocuments){document.ClientId=Client.Id;document.SubmittedByUserId=User.Id;db.ClientDocuments.Add(document);}
                    db.SaveChanges();
                    transaction.Commit();
                    if(subscription.IsFreePlan)return RedirectToAction(nameof(Login),new{portal="merchant"}).WithSuccess(Labels.Success,Messages.ClientFreeCreated);
                    return RedirectToAction("Index", "Home").WithSuccess(Labels.Success, Messages.ClientPaidPending);
                }
                catch (Exception ex)
                {
                    documentStorage.Delete(stagedDocuments.SelectMany(d=>d.Files));
                    if(stagedImage!=null)profileImages.Delete(new[]{stagedImage});
                    ModelState.AddModelError(string.Empty,ex is System.ComponentModel.DataAnnotations.ValidationException?ex.Message:Messages.SaveFailed);
                    return View(ClientModel);
                }
            }
            else
            {
                return View(ClientModel);
            }
        }
        public IActionResult Index(string returnUrl)
        {ViewData["ReturnUrl"]=Url.IsLocalUrl(returnUrl)?returnUrl:null;return View();}
        [HttpGet]
        public IActionResult Login(string returnUrl,string portal="user")
        {PortalLogin.Prepare(this,PortalLogin.Normalize(portal),returnUrl);return View(new LoginViewModel());}
        [HttpPost,Microsoft.AspNetCore.Mvc.ValidateAntiForgeryToken]
        public Task<IActionResult> Login(LoginViewModel model,string returnUrl,string portal="user")
        {return PortalLogin.Authenticate(this,loginUser,new ClientUserRepository(db),model,PortalLogin.Normalize(portal),returnUrl);}

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index","Login",new{area=""});
        }


        //public IActionResult Subscription ()
        //{

        //    var list = feture.List().Join(db.Subscriptiontypes, G => G.Id_Subscriptiontype, C => C.Id, (G, C) => new
        //    {
        //        Id = G.Id,
        //        Name = G.Name,
        //        subscripname = C.Name,
        //        subscriptId = G.Id_Subscriptiontype,
        //        Description = G.Description,
        //        Value = G.Value

        //    });
        //    List<FetureSubscriptionViewModel> futurelist = new List<FetureSubscriptionViewModel>();
        //    foreach (var item in list)
        //    {
        //        futurelist.Add(new FetureSubscriptionViewModel
        //        {
        //            Id = item.Id,
        //            Name = item.Name,
        //            Name_Subscriptiontype = item.subscripname,
        //            Id_Subscriptiontype = item.subscriptId,
        //            Value = item.Value

        //        });
        //    }

        //    return View(futurelist);
        //}
     public JsonResult GetSubTyp(int id)
        {
            return Json(db.Subscriptiontypes.Where(Q => Q.SubscriptionId == id).ToList());
        }

        [HttpGet]
        public IActionResult PackageQuote(int id,int months=1)
        {
            if(months!=1 && months!=3 && months!=12)return BadRequest();
            var plan=db.FetureSubscriptions.AsNoTracking().FirstOrDefault(p=>p.Id==id && p.IsConfigured && p.State);
            if(plan==null)return NotFound();
            var amount=months==12?plan.AnnualPrice:months==3?plan.QuarterlyPrice:plan.MonthlyPrice;
            return Json(new{BaseAmount=amount,TotalAmount=decimal.Round(amount*(1+plan.TaxRate/100m),2,MidpointRounding.AwayFromZero),plan.Currency,
                plan.ActiveListingLimit,plan.ListingDurationDays,plan.MaxImages,plan.TeamMembersLimit,plan.MonthlyPromotionCredits});
        }

        public JsonResult GetFetureTyp(int id)
        {

            return Json(db.FetureSubscriptions.Where(Q => Q.Id_Subscriptiontype == id && Q.State && Q.IsConfigured).ToList());
        }
        public JsonResult GetFetureTypdata(int id)
        {
            return Json(db.FetureSubscriptions.Where(Q => Q.Id == id && Q.State && Q.IsConfigured).FirstOrDefault());
        }

        public JsonResult GetGovernmet(int id)
        {
            return Json(db.Governorates.Where(Q => Q.CountryID == id).ToList());
        }

        public JsonResult GetCity(int id)
        {
            return Json(db.Cites.Where(Q => Q.GovernmentId == id).ToList());
        }
        public JsonResult GetArea(int id)

        {
            return Json(db.Areaes.Where(Q => Q.CityId == id).ToList());
        }

        public JsonResult GetProudct(int id)

        {
            return Json(db.ProductsOrServices.Where(Q => Q.CategoryId == id).ToList());
        }

        public JsonResult GetProductData(int id)
        {
            List<ProductFields> ProductFieldsList = productFields.FindList(id);
            return Json(new {  ProductFields = ProductFieldsList });
        }

        public JsonResult GetOrderBylatandlong(double  lat , double log)
        {
            Helper helper = new Helper();
            List<OrderViewModel> orderViewModels = new List<OrderViewModel>();
            var order = db.Orders
                .Include(q => q.Areaes)
                .ThenInclude(q => q.City)
                .ThenInclude(q => q.Governorates)
                .ThenInclude(q => q.Country)
                .Include(q => q.ProductsOrServices)
                .ThenInclude(q => q.Category)
                .Include(q => q.AppUsers)
                .Include(q => q.Image_Orders)
                .Include(q => q.TypeOfOrder)
                .Where(helper.GetPredecetListOrder())
                .Select(q => helper.selectOrderViewModel(q)).ToList();
            List<OrderViewModel> ordertrue = new List<OrderViewModel>();
            foreach (var item in order)
            {
                var res = haversine(lat, log, item.lat, item.longu);
                if (res)
                {
                   
                    ordertrue.Add(new OrderViewModel
                    {
                        Id = item.Id,
                        Area_name = item.Area_name,
                        city_name = item.city_name,
                        Gover_name = item.Gover_name,
                        Title = item.Title,
                        UrlImag = item.UrlImag,
                        lat = item.lat,
                        longu = item.longu,
                        Type_name = item.Type_name,
                        Value = item.Value

                    });
                }
            }
            return Json(ordertrue);
        }

        static bool haversine(double lat1, double lon1,
                        double lat2, double lon2)
        {
            // distance between latitudes and longitudes 
            double dLat = (Math.PI / 180) * (lat2 - lat1);
            double dLon = (Math.PI / 180) * (lon2 - lon1);

            // convert to radians 
            lat1 = (Math.PI / 180) * (lat1);
            lat2 = (Math.PI / 180) * (lat2);

            // apply formulae 
            double a = Math.Pow(Math.Sin(dLat / 2), 2) +
                    Math.Pow(Math.Sin(dLon / 2), 2) *
                    Math.Cos(lat1) * Math.Cos(lat2);
            double rad = 6371;
            double c = 2 * Math.Asin(Math.Sqrt(a));
            double km = rad * c;
            if (km < 1500)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private void PrepareClientForm(int? clientTypeId=null,List<ClientDocumentUploadViewModel> drafts=null)
        {
            ViewBag.RegistrationDocuments=RegistrationDocumentModels(clientTypeId,drafts);
            ViewBag.FreePlanTypes=db.ClientTypes.Where(t=>t.State && t.AllowFreePlan).Select(t=>t.Id).ToList();
            ViewBag.PackagePlans=db.FetureSubscriptions.Where(p=>p.IsConfigured && p.State).ToList();

            ViewBag.Industries = industries.List();
            ViewBag.ClientTypes = new SelectList(clientTypes.List().Where(t => t.State), "Id",
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "Name" : "NameEn");
            ViewBag.feture = feture.List();
            ViewBag.CurrentDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}