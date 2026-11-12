using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
namespace Aswaqnaa.Controllers
{
    [Authorize(Roles="Admin,User,Client,ClientUser")]
    [ClientUserAccess]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class UserRequestController : Controller
    {
        private readonly IUserRequest requests;
        private readonly ILogger<UserRequestController> logger;
        private readonly GuestInterestAccess guest;
        public UserRequestController(IUserRequest requests,ILogger<UserRequestController> logger,GuestInterestAccess guest){this.requests=requests;this.logger=logger;this.guest=guest;}
        private int ActorId=>int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id)?id:0;
        public IActionResult Index(int? status,int? clientId,int? orderId,int page=1)
        {
            if(status.HasValue && (status<0 || status>3))return BadRequest();
            try{return View(requests.Interests(ActorId,status,clientId,orderId,page));}catch(ValidationException){return Forbid();}
        }
        [AllowAnonymous]
        public IActionResult Create(int orderId)
        {
            if(!User.IsInRole("User"))return RedirectToAction(nameof(GuestCreate),new{orderId});
            try{var existing=requests.ExistingInterest(ActorId,orderId);if(existing.HasValue)return RedirectToAction(nameof(Details),new{id=existing.Value});return View(requests.InterestQuote(ActorId,orderId));}
            catch(ValidationException){return NotFound();}
        }
        [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="User")]
        public IActionResult Create([Bind("OrderId,Message")] UserRequestCreateViewModel model)
        {
            if(!ModelState.IsValid)return CreateForm(model);
            try{var id=requests.CreateInterest(ActorId,model);TempData["InterestMessage"]=Messages.InterestCreated;return RedirectToAction(nameof(Details),new{id});}
            catch(ValidationException ex){ModelState.AddModelError(string.Empty,ex.Message);return CreateForm(model);}
            catch(Exception ex){logger.LogError(ex,"Could not submit property interest.");ModelState.AddModelError(string.Empty,Messages.SaveFailed);return CreateForm(model);}
        }
        [AllowAnonymous]
        public IActionResult GuestCreate(int orderId)
        {
            try
            {
                var hash=guest.Visitor(HttpContext,true);var existing=requests.ExistingGuestInterest(hash,orderId);
                if(existing.HasValue)return RedirectToAction(nameof(GuestThanks),new{id=existing.Value});
                var model=requests.GuestInterestQuote(orderId);model.FormProof=guest.Form(orderId,hash);return View(model);
            }
            catch(ValidationException){return NotFound();}
        }
        [AllowAnonymous,HttpPost,ValidateAntiForgeryToken]
        public IActionResult GuestCreate([Bind("OrderId,ContactName,ContactPhone,ContactEmail,ContactConsent,Message,FormProof,Website")] GuestInterestViewModel model)
        {
            var hash=guest.Visitor(HttpContext);
            if(!guest.ValidForm(model.OrderId,hash,model.FormProof) || !string.IsNullOrEmpty(model.Website))ModelState.AddModelError(string.Empty,ValidationMessages.GuestProofInvalid);
            if(!model.ContactConsent)ModelState.AddModelError(nameof(model.ContactConsent),ValidationMessages.GuestConsentRequired);
            if(ModelState.IsValid)
            {
                var existing=requests.ExistingGuestInterest(hash,model.OrderId);
                if(existing.HasValue)return RedirectToAction(nameof(GuestThanks),new{id=existing.Value});
                if(!guest.AllowSubmission(HttpContext,hash)){Response.StatusCode=429;ModelState.AddModelError(string.Empty,ValidationMessages.GuestTooMany);}
                else try{var id=requests.CreateGuestInterest(model,hash);return RedirectToAction(nameof(GuestThanks),new{id});}
                catch(ValidationException ex){ModelState.AddModelError(string.Empty,ex.Message);}
                catch(Exception ex){logger.LogError(ex,"Could not submit guest enquiry.");ModelState.AddModelError(string.Empty,Messages.SaveFailed);}
            }
            try{var quote=requests.GuestInterestQuote(model.OrderId);model.OrderTitle=quote.OrderTitle;model.InterestType=quote.InterestType;model.FormProof=guest.Form(model.OrderId,guest.Visitor(HttpContext,true));ModelState.Remove(nameof(model.FormProof));return View(model);}catch(ValidationException){return NotFound();}
        }
        [AllowAnonymous]
        public IActionResult GuestThanks(int id)
        {var request=requests.GuestInterest(guest.Visitor(HttpContext),id);return request==null?(IActionResult)NotFound():View(request);}
        [Authorize(Roles="User")]
        public IActionResult LinkGuest(int id)
        {var request=requests.GuestInterest(guest.Visitor(HttpContext),id);return request==null?(IActionResult)NotFound():View(request);}
        [Authorize(Roles="User"),HttpPost,ValidateAntiForgeryToken,ActionName("LinkGuest")]
        public IActionResult LinkGuestConfirmed(int id)
        {
            try{var linked=requests.ClaimGuestInterest(ActorId,id,guest.Visitor(HttpContext));TempData["InterestMessage"]=linked==id?Messages.GuestLinked:Messages.GuestExisting;return RedirectToAction(nameof(Details),new{id=linked});}
            catch(ValidationException){return NotFound();}
        }
        private IActionResult CreateForm(UserRequestCreateViewModel model)
        {try{var quote=requests.InterestQuote(ActorId,model.OrderId);quote.Message=model.Message;return View("Create",quote);}catch(ValidationException){return NotFound();}}
        public IActionResult Details(int id,int? beforeMessageId)
        {try{var thread=requests.InterestThread(ActorId,id,beforeMessageId);return thread==null?(IActionResult)NotFound():View(thread);}catch(ValidationException){return NotFound();}}
        [HttpPost,ValidateAntiForgeryToken]
        public IActionResult Send([Bind("RequestId,Body,OperationKey")] UserRequestMessageViewModel model)
        {
            try
            {
                var thread=requests.InterestThread(ActorId,model.RequestId);if(thread==null)return NotFound();
                if(thread.IsAdmin || !thread.Request.IsInterest)return Forbid();
                if(ModelState.IsValid){requests.SendInterestMessage(ActorId,model);TempData["InterestMessage"]=Messages.InterestSent;return RedirectToAction(nameof(Details),new{id=model.RequestId});}
                thread.Reply=model;return View("Details",thread);
            }
            catch(ValidationException ex){return ThreadError(model.RequestId,ex.Message,model);}
            catch(Exception ex){logger.LogError(ex,"Could not send enquiry message.");return ThreadError(model.RequestId,Messages.SaveFailed,model);}
        }
        private IActionResult ThreadError(int id,string error,UserRequestMessageViewModel reply=null)
        {
            try{var thread=requests.InterestThread(ActorId,id);if(thread==null)return NotFound();ModelState.AddModelError(string.Empty,error);if(reply!=null)thread.Reply=reply;return View("Details",thread);}
            catch(ValidationException){return NotFound();}
        }
        [HttpPost,ValidateAntiForgeryToken]
        public IActionResult ChangeStatus(int id,int status,byte[] rowVersion)
        {
            try{requests.ChangeInterestStatus(ActorId,id,status,rowVersion);TempData["InterestMessage"]=Messages.InterestUpdated;return RedirectToAction(nameof(Details),new{id});}
            catch(ValidationException ex){return ThreadError(id,ex.Message);}
            catch(Exception ex){logger.LogError(ex,"Could not change enquiry status.");return ThreadError(id,Messages.SaveFailed);}
        }
        [HttpPost,ValidateAntiForgeryToken]
        public IActionResult MarkRead(int id,byte[] rowVersion)
        {try{return Json(new{rowVersion=Convert.ToBase64String(requests.ReadInterest(ActorId,id,rowVersion))});}catch(ValidationException){return StatusCode(409);} }
        public IActionResult Updates(int id)
        {try{var update=requests.InterestUpdates(ActorId,id);return update==null?(IActionResult)NotFound():Json(update);}catch(ValidationException){return NotFound();}}
        public IActionResult Unread()
        {try{return Json(new{count=requests.UnreadInterests(ActorId)});}catch(ValidationException){return Forbid();}}
        // Old bookmarks enter the same authorized inbox/thread. Unsafe legacy reply and rating writes are deliberately retired.
        public IActionResult MyRequest()=>RedirectToAction(nameof(Index));
        public IActionResult RequestToClient()=>RedirectToAction(nameof(Index));
        public IActionResult ClientResponse(int reqNum)=>RedirectToAction(nameof(Details),new{id=reqNum});
    }
}
