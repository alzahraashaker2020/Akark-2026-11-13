using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using AswaqnaDAL.Resources;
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
    [Authorize]
    public partial class UserController : Controller
    {
        private readonly IRepository<AppUsers> users;
        private readonly IRepository<Clients> clients;
        private readonly IRepository<ClientType> clientTypes;
        private readonly AswaknaContext db;
        private readonly IRepository<Industries> industries;

        [Obsolete]
        private readonly IWebHostEnvironment hostingEnvironment;
        private readonly IRepository<Requests> requests;
        private readonly IRepository<RequestDetails> requestDetails;
        private readonly IUser userRole;
        private readonly IRequestDetailsRepository requestDetailsList;
        private readonly IClientRepository client;
        private readonly IRepository<ProductData> productData;

        [Obsolete]
        public UserController(IRepository<AppUsers> Users,IRepository<Clients> Clients,
            IRepository<Industries> Industries, IWebHostEnvironment hostingEnvironment,
            IRepository<Requests> Requests,IRepository<RequestDetails> RequestDetails,IUser UserRole,
            IRequestDetailsRepository RequestDetailsList,IClientRepository Client,IRepository<ProductData> ProductData, IRepository<ClientType> clientTypes, AswaknaContext db)
        {
            users = Users;
            clients = Clients;
            this.clientTypes = clientTypes; this.db = db;
            industries = Industries;
            this.hostingEnvironment = hostingEnvironment;
            requests = Requests;
            requestDetails = RequestDetails;
            userRole = UserRole;
            requestDetailsList = RequestDetailsList;
            client = Client;
            productData = ProductData;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ChangePassword(int Id)
        {
            var actor=AccountActor();if(actor==0 || (Id!=0 && Id!=actor))return NotFound();
            return View(new ChangepasswordViewModel{userId=actor});
        }
        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangepasswordViewModel model)
        {
            var actor=AccountActor();if(actor==0 || model.userId!=actor)return NotFound();
            if(ModelState.IsValid)
            {
                using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                var user=db.AppUsers.FromSqlInterpolated($"SELECT * FROM dbo.AppUsers WITH (UPDLOCK,HOLDLOCK) WHERE id={actor}").FirstOrDefault();
                if(user==null || user.State!=true)return NotFound();
                if(!AswaqnaDAL.Security.AccountSecurity.Verify(user,model.OldPassword))ModelState.AddModelError(nameof(model.OldPassword),ValidationMessages.SecurityOldPassword);
                else
                {
                    AswaqnaDAL.Security.AccountSecurity.SetPassword(user,model.NewPassword);db.SaveChanges();transaction.Commit();
                    await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
                    HttpContext.Session.Clear();TempData["PortalMessage"]=Messages.SecurityPasswordChanged;
                    return RedirectToAction("Index","Login",new{area=""});
                }
            }
            model.OldPassword=null;model.NewPassword=null;model.ConfirmNewPassword=null;
            foreach(var key in new[]{nameof(model.OldPassword),nameof(model.NewPassword),nameof(model.ConfirmNewPassword)})
                if(ModelState.TryGetValue(key,out var entry)){entry.RawValue=null;entry.AttemptedValue=null;}
            return View(model);
        }

        [Authorize(Roles = "Admin ,Supervisor")]
        public ActionResult GetClients()
        {
           var Clients= clients.List();
            List<Clients> ClientsList = new List<Clients>();
            foreach (var client in Clients)
            {
                if(client.DeleteState==false)
                {
                    ClientsList.Add(client);
                }
            }
            
            return View(ClientsList);
        }

        [Authorize(Roles = "Admin ,Supervisor")]
        public ActionResult GetEndUser() {
            var EndUser = userRole.GetUsersByRolID(3);
            return View(EndUser);
        
        
        }


        [Authorize(Roles = "Admin ,Supervisor")]
        public IActionResult ClientDetails(int id)
        {
            var Client = clients.Find(id);
            if (Client != null)
            {
                ViewBag.renewDate = Client.RenewDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                ViewBag.subscrDate = Client.SubscrDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                ViewBag.DocumentRequirements = new ClientDocumentRequirementsViewModel
                {
                    HasClientType = Client.ClientType != null,
                    ClientTypeName = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? Client.ClientType?.Name : Client.ClientType?.NameEn,
                    Requirements = db.ClientTypeDocuments.Include(r => r.DocumentType)
                        .Where(r => r.ClientTypeId == Client.ClientTypeId && r.State && r.DocumentType.State).OrderBy(r => r.Id).ToList()
                };
                return View(Client);
            }
            else
            {
                return RedirectToAction("GetClients").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
     
        
        
        [Authorize(Roles = "Admin ,Supervisor")]
        public IActionResult ClientEdit(int id)
        {
            var Client = clients.Find(id);
            if (Client != null)
            {
                PrepareClientTypes(Client.ClientTypeId);
                ViewBag.ManagedSubscription=db.CLientFeatureSubscriptions.Any(s=>s.CLientID==Client.Id && s.IsManaged);
                return View(Client);
            }
            else
            {
                return RedirectToAction("GetClients").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
      
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin ,Supervisor")]
        public IActionResult ClientEdit(ClientEditViewModel model)
        {
            var existing = clients.Find(model.Id);
            if (existing == null || existing.User == null) return NotFound();
            PrepareClientTypes(existing.ClientTypeId);
            ViewBag.ManagedSubscription=db.CLientFeatureSubscriptions.Any(s=>s.CLientID==existing.Id && s.IsManaged);
            var selected = model.ClientTypeId.HasValue ? clientTypes.Find(model.ClientTypeId.Value) : null;
            if ((model.ClientTypeId.HasValue && (selected == null || (!selected.State && model.ClientTypeId != existing.ClientTypeId)))
                || (!model.ClientTypeId.HasValue && existing.ClientTypeId.HasValue))
                ModelState.AddModelError(nameof(model.ClientTypeId), ValidationMessages.InvalidClientType);
            if (model.User == null) return BadRequest();
            if (!ModelState.IsValid)
            {
                existing.ClientTypeId = model.ClientTypeId;
                return View(existing);
            }
            try
            {
                using var transaction = db.Database.BeginTransaction();
                var usr = existing.User;
                usr.RealName = model.User.RealName;
                usr.Address = model.User.Address;
                usr.Email = model.User.Email;
                usr.State = model.User.State;
                existing.ClientTypeId = model.ClientTypeId;

                if(!db.CLientFeatureSubscriptions.Any(s=>s.CLientID==existing.Id && s.IsManaged))
                {existing.SubscrTypeByMonths = model.SubscrTypeByMonths;existing.SubscrDate = model.SubscrDate;existing.RenewDate = model.RenewDate;}
                users.Update(usr);
                clients.Update(existing);
                transaction.Commit();
                return RedirectToAction("ClientDetails", new { id = existing.Id })
                    .WithSuccess(Labels.Success, Messages.SavedSuccessfully);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, Messages.SaveFailed);
                return View(existing);
            }
        }

        private void PrepareClientTypes(int? currentType)
        {
            ViewBag.ClientTypes = new SelectList(clientTypes.List().Where(t => t.State || t.Id == currentType), "Id",
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "Name" : "NameEn", currentType);
        }

        [Authorize(Roles = "Admin ,Supervisor")]
        public IActionResult ClientDelete(int id)
        {
            var client = clients.Find(id);
            if (client != null)
            {
                DateTime RenewDat = (DateTime)client.RenewDate;
                DateTime subscrDat = (DateTime)client.SubscrDate;
                ViewBag.renewDate = RenewDat.Year + "-" + RenewDat.Month + "-" + RenewDat.Day;
                ViewBag.subscrDate = subscrDat.Year + "-" + subscrDat.Month + "-" + subscrDat.Day;
                return View(client);
            }
            else
            {
                return RedirectToAction("GetClients").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
      
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin ,Supervisor")]
        public IActionResult ClientDelete(int id, Clients Client)
        {
            try
            {
                clients.Delete(id);
                return RedirectToAction("GetClients").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("GetClients").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

      
        
        private int AccountActor()=>int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.PrimarySid)?.Value,out var id)?id:0;
        [HttpGet]
        public IActionResult UserProfile(int id)
        {
            var actor=AccountActor();if(actor==0 || (id!=0 && id!=actor))return NotFound();
            var user=users.Find(actor);return user==null?(IActionResult)NotFound():View(user);
        }
        [HttpGet]
        public IActionResult EditUserProfile(int ID)
        {
            var actor=AccountActor();if(actor==0 || (ID!=0 && ID!=actor))return NotFound();
            var user=users.Find(actor);if(user==null)return NotFound();
            return View(new UserEditProfileViewModel{Id=actor,UserName=user.UserName,Phone=user.Phone,Email=user.Email,ExistingImagePath=user.Image,Address=user.Address});
        }
        [HttpPost,ValidateAntiForgeryToken,RequestSizeLimit(6291456)]
        public async Task<IActionResult> EditUserProfile([Bind("Id,UserName,Phone,Email,Address,Image")]UserEditProfileViewModel model,[FromServices]Aswaqnaa.Help.ListingImageStorage images)
        {
            var actor=AccountActor();if(actor==0 || model.Id!=actor)return NotFound();
            var user=users.Find(actor);if(user==null)return NotFound();model.ExistingImagePath=user.Image;
            var name=model.UserName?.Trim();
            if(name!=null && db.AppUsers.Any(u=>u.Id!=actor && u.UserName==name))ModelState.AddModelError(nameof(model.UserName),ValidationMessages.PortalDuplicateUser);
            if(!ModelState.IsValid)return View(model);
            string saved=null;var old=user.Image;var renamed=user.UserName!=name;
            try
            {
                if(model.Image!=null){images.Validate(new[]{model.Image});saved=images.Save(model.Image);}
                user.UserName=name;user.Phone=model.Phone.Trim();user.Email=model.Email.Trim();user.Address=model.Address?.Trim();
                if(saved!=null)user.Image=saved;users.Update(user);
            }
            catch(Exception ex)
            {
                if(saved!=null)images.Delete(new[]{saved});
                ModelState.AddModelError(string.Empty,ex is System.ComponentModel.DataAnnotations.ValidationException?ex.Message:Messages.SaveFailed);return View(model);
            }
            // Delete only application-generated, unshared image names from stored data, never a posted path.
            if(saved!=null && old!=null && System.Text.RegularExpressions.Regex.IsMatch(old,@"\A[a-f0-9]{32}\.(jpg|jpeg|png|webp)\z") && !db.AppUsers.Any(u=>u.Id!=actor && u.Image==old) && !db.ImageOrder.Any(i=>i.Url==old))images.Delete(new[]{old});
            if(renamed){await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);return RedirectToAction("Index","Login",new{area=""});}
            return RedirectToAction(nameof(UserProfile),new{id=actor}).WithSuccess(Labels.Success,Messages.SecurityProfileSaved);
        }

        //public IActionResult UserOrClientRequests(int ID)
        //{
        //    //ID is UserId
        //    AppUsers user = users.Find(ID);
        //    var Client = client.FindByUserId(ID);
        //    ViewBag.UserId = ID;
        //    //if user is Client
        //    if (user.Role.Name =="Client")
        //    {
        //        ViewBag.ClientId = Client.Id;
        //        var requestDetailsList = requestDetails.List();
        //        List<RequestDetails> RequestDetList = new List<RequestDetails>();
             
        //        var RequestDetails= requestDetailsList.Where(c => c.ClientId == Client.Id && c.State == "تحت التنفيذ").ToList();

        //        return View("ClientRequests", RequestDetails);

        //    }//if user is user
        //    else if (user.Role.Name =="User")
        //    {
        //        var requestList = requests.List();
        //        List<Requests> RequestList = requestList.Where(u => u.UserId == ID && u.State == "تحت التنفيذ").ToList();

        //        return View("UserRequests", RequestList);
        //    }
        //    return RedirectToAction("Index","home", new { area = "Admin" }).WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //}

        //public JsonResult GetExcutedClientRequests(int ClientId)
        //{
        //    var ClientRequestsList = requestDetailsList.FindListByClientId(ClientId);
        //    List<RequestDetails> ExcutedClientRequestsList = ClientRequestsList.Where(r => r.State == "تم التنفيذ").ToList();
        //    return Json(new { ExcutedClientRequests= ExcutedClientRequestsList });
        //}
        //public JsonResult GetCanceledClientRequests(int ClientId)
        //{
        //    var ClientRequestsList = requestDetailsList.FindListByClientId(ClientId);
        //    List<RequestDetails> CanceledClientRequestsList = ClientRequestsList.Where(r => r.State == "تم الالغاء").ToList();
        //    return Json(new { CanceledClientRequests = CanceledClientRequestsList });
        //}

        //public JsonResult GetExcutedUserRequests(int UserId)
        //{
        //    var UserRequestsList = requests.FindList(UserId);
        //    List<Requests> ExcutedUserRequestsList = UserRequestsList.Where(r => r.State == "تم التنفيذ").ToList();
        //    return Json(new { ExcutedUserRequests = ExcutedUserRequestsList });
        //}
        //public JsonResult GetCanceledUserRequests(int UserId)
        //{
        //    var UserRequestsList = requests.FindList(UserId);
        //    List<Requests> CanceledUserRequestsList = UserRequestsList.Where(r => r.State == "تم الالغاء").ToList();
        //    return Json(new { CanceledUserRequests = CanceledUserRequestsList });
        //}

        //public IActionResult UserRequestDetails(int ID)
        //{
        //    //ID is RequestId
        //    var Request = requests.Find(ID);
        //    if (Request != null)
        //    {
        //        decimal RequestTotal = 0;
        //        foreach(var item in Request.RequestDetails)
        //        {
        //            RequestTotal += item.Total;
        //        }
        //        ViewBag.RequestTotal = RequestTotal;
        //        return View(Request);
        //    }
        //    else
        //    {
        //        return RedirectToAction("UserOrClientRequests", new { id = Request.UserId }).WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //    }
            
        //}

        //public IActionResult UserRequestEdit(int ID)
        //{
        //    Requests Request = requests.Find(ID);
        //    if (Request != null)
        //    {
        //        Request.State = "تم التنفيذ";
        //        requests.Update(Request);
        //        ViewBag.UserId = Request.UserId;
        //        var requestList = requests.List();
        //        List<Requests> RequestList = requestList.Where(u => u.UserId == Request.UserId && u.State == "تحت التنفيذ").ToList();

        //        return View("UserRequests", RequestList).WithSuccess("شكرا !!", "تم الاستلام بنجاح");
        //    }
        //    else
        //    {
        //        ViewBag.UserId = Request.UserId;
        //        var requestList = requests.List();
        //        List<Requests> RequestList = requestList.Where(u => u.UserId == Request.UserId && u.State == "تحت التنفيذ").ToList();

        //        return View("UserRequests", RequestList).WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //    }

        //}
        //public IActionResult ClientRequestDetails(int ID)
        //{
        //    //ID is RequestDetailsId
        //    var RequestDetails = requestDetails.Find(ID);
        //    if (RequestDetails != null)
        //    {
        //        return View(RequestDetails);
        //    }
        //    else
        //    {
        //        return RedirectToAction("UserOrClientRequests", new { id = RequestDetails.Client.UserId }).WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //    }
        //}

        //public IActionResult ClientRequestEdit(int id)
        //{
        //    var RequestDetails = requestDetails.Find(id);
        //    ViewBag.Industries = industries.List();
        //    if (RequestDetails != null)
        //    {
        //        TempData["state"] = RequestDetails.State;
        //        return View(RequestDetails);
        //    }
        //    else
        //    {
        //        return RedirectToAction("UserOrClientRequests", new { id = RequestDetails.Client.UserId }).WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //    }
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult ClientRequestEdit(RequestDetails RequestDetails)
        //{
        //    try
        //    {
        //        string previousState = TempData["state"] as string;
        //        if (previousState != "تم الالغاء" && RequestDetails.State == "تم الالغاء")
        //        {
                    
        //            //to change total Quantity of product
        //            var ProdData = productData.List().Where(p => p.ProdOrServId == RequestDetails.ProdOrServId
        //            && p.ClientId == RequestDetails.ClientId && p.ProductField.Field.Name == "الكمية").FirstOrDefault();

        //            //ProdData.Value = ProdData.Value + RequestDetails.Quantity;
        //            productData.Update(ProdData);

        //        }
        //        requestDetails.Update(RequestDetails);
        //        if(User.IsInRole("Admin")){
        //            return RedirectToAction("ClientRequests","Request").WithSuccess("احسنت !!", "تم التعديل بنجاح");
        //        }
        //        else
        //        {
        //            return RedirectToAction("UserOrClientRequests", new { id = RequestDetails.Client.UserId }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
        //        }
                
        //    }
        //    catch (Exception ex)
        //    {
        //        return RedirectToAction("ClientRequestEdit").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
        //    }

        //}


        //public IActionResult ClientRequestCancel(int id)
        //{
        //    var RequestDetails = requestDetails.Find(id);
        //    if (RequestDetails != null)
        //    {
        //        return View(RequestDetails);
        //    }
        //    else
        //    {
        //        return RedirectToAction("UserOrClientRequests", new { id = RequestDetails.Client.UserId }).WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //    }
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult ClientRequestCancel(int id, RequestDetails RequestDetails)
        //{
        //    try
        //    {
        //        //it  change State to Cancel("تم الالغاء")
        //        RequestDetails RequestDetail=  requestDetails.Find(id);
        //        RequestDetail.State = "تم الالغاء";
        //        requestDetails.Update(RequestDetail);
        //        return RedirectToAction("UserOrClientRequests", new { id = RequestDetail.Client.UserId }).WithSuccess("احسنت !!", "تم الالغاء بنجاح");
        //    }
        //    catch (Exception)
        //    {
        //        return RedirectToAction("UserOrClientRequests", new { id = RequestDetails.Client.UserId }).WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
        //    }

        //}

       
    }
}