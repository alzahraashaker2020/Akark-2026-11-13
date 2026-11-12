using Microsoft.EntityFrameworkCore;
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
    [Authorize(Roles = "Admin ,Supervisor")]
    public class RequestController : Controller
    {
        private readonly IRepository<Requests> requests;
        private readonly IRepository<RequestDetails> requestDetails;
        private readonly IRequestDetailsRepository clientRequestDetails;
        private readonly IRepository<AppUsers> users;
        private readonly IRepository<Clients> clients;
        private readonly IClientRepository client;
        private readonly IRepository<ProductData> productData;

        public RequestController(IRepository<Requests> Requests,IRepository<RequestDetails> RequestDetails,
            IRequestDetailsRepository ClientRequestDetails,IRepository<AppUsers> Users,IRepository<Clients> Clients
            , IClientRepository Client,IRepository<ProductData> ProductData)
        {
            
            requests = Requests;
            requestDetails = RequestDetails;
            clientRequestDetails = ClientRequestDetails;
            users = Users;
            clients = Clients;
            client = Client;
            productData = ProductData;
        }
        [HttpGet]
        public IActionResult UserRequests([FromServices]AswaknaContext db,int? userId,int? status,int page=1)
        {
            if(status.HasValue && (status<0 || status>2))return BadRequest();
            var query=db.Requests.AsNoTracking().Include(r=>r.User).AsQueryable();
            if(userId.HasValue)query=query.Where(r=>r.UserId==userId);
            if(status==0)query=query.Where(r=>r.State=="تحت التنفيذ");
            if(status==1)query=query.Where(r=>r.State=="تم التنفيذ");
            if(status==2)query=query.Where(r=>r.State=="تم الالغاء" || r.State=="تم الإلغاء");
            var count=query.Count();var pages=Math.Max(1,(count+19)/20);page=Math.Clamp(page,1,pages);
            ViewBag.Users=db.AppUsers.AsNoTracking().Where(u=>u.RoleId==3 || db.Requests.Any(r=>r.UserId==u.Id)).OrderBy(u=>u.UserName).Select(u=>new{u.Id,u.UserName}).ToList();
            ViewBag.UserId=userId;ViewBag.Status=status;ViewBag.Page=page;ViewBag.PageCount=pages;
            return View(query.OrderByDescending(r=>r.Date).ThenByDescending(r=>r.Id).Skip((page-1)*20).Take(20).Select(r=>new Requests{Id=r.Id,UserId=r.UserId,User=r.User,Date=r.Date,State=r.State,Desc=r.Desc}).ToList());
        }
        [HttpGet]
        public IActionResult UserRequestDetails(int id,[FromServices]AswaknaContext db)
        {
            var request=db.Requests.AsNoTracking().Where(r=>r.Id==id).Select(r=>new Requests{Id=r.Id,UserId=r.UserId,User=r.User,Date=r.Date,State=r.State,Desc=r.Desc}).FirstOrDefault();
            if(request!=null)request.RequestDetails=db.RequestDetails.AsNoTracking().Where(d=>d.RequestId==id).Select(d=>new RequestDetails{Id=d.Id,State=d.State,Desc=d.Desc,ProdOrServ=d.ProdOrServ}).ToList();
            if(request==null)return NotFound();return View(request);
        }

        //public JsonResult GetUnderExcutedRequests(int UserId)
        //{
        //    var requestList = requests.List();

        //    var Request = requestList.Where(c => c.UserId== UserId && c.State == "تحت التنفيذ").ToList();

        //    return Json(new { UserRequests= Request });
        //}




        //public JsonResult GetUnderExcutedRequestDetails(int UserId)
        //{
        //    var Client = client.FindByUserId(UserId);
        //    var requestDetailsList = requestDetails.List();

        //    var RequestDetails = requestDetailsList.Where(c => c.ClientId == Client.Id && c.State == "تحت التنفيذ").ToList();

        //    return Json(new { UnderExcutedRequestDetails = RequestDetails });
        //}


        //public JsonResult GetExcutedRequests(int UserId)
        //{
        //    var Client = client.FindByUserId(UserId);
        //    var RequestDetailsList = requestDetails.List();

        //    var ExcutedRequestDetailsList = RequestDetailsList.Where(c => c.ClientId == Client.Id && c.State == "تم التنفيذ").ToList();

        //    return Json(new { ExcutedRequestDetails = ExcutedRequestDetailsList });
        //}
        
        
        //public JsonResult GetCanceledRequests(int UserId)
        //{
        //    var Client = client.FindByUserId(UserId);
        //    var RequestDetailsList = requestDetails.List();

        //    var CanceledRequestDetailsList = RequestDetailsList.Where(c => c.ClientId == Client.Id && c.State == "تم الالغاء").ToList();

        //    return Json(new { CanceledRequestDetails = CanceledRequestDetailsList });
        //}


        public IActionResult ClientRequests(int?active)
        {
            var UserList = users.List();
            ViewBag.actv= UserList.Where(u => u.State == true&&u.Role.Name == "Client").ToList();
            ViewBag.notactv = UserList.Where(u => u.State == false&& u.Role.Name == "Client").ToList();
            ViewBag.change = null;
           
            
            if (active == null)
            {
                List<AppUsers> Clients = UserList.Where(u=>u.Role.Name=="Client").ToList();
                ViewBag.Clients = Clients;
               
            }

            else if (active == 1) //NotActivated
            {
                List<AppUsers> NotActv_Clients = UserList.Where(r => r.Role.Name == "Client" && r.State == false).ToList();
                ViewBag.Clients = NotActv_Clients;
                ViewBag.change = "notactv";
            }
            else if(active==2) //Activated
            {
                List<AppUsers> Actv_Clients = UserList.Where(r => r.Role.Name == "Client" && r.State == true).ToList();
                ViewBag.Clients = Actv_Clients;
                ViewBag.change = "actv";


            }
            return View();
        }


        //ACtivRequestCheckBox
        //4-3
        [HttpPost]
        public IActionResult Active_Req(int[] activate,[FromServices]AswaknaContext db)
        {
            var ids=(activate??Array.Empty<int>()).Distinct().ToList();
            if(ids.Count==0 || ids.Count>100)return BadRequest();
            using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            var selected=db.AppUsers.Where(u=>ids.Contains(u.Id) && u.RoleId==2).ToList();
            if(selected.Count!=ids.Count)return NotFound();
            foreach(var user in selected)user.State=user.State!=true;
            db.SaveChanges();transaction.Commit();
            return RedirectToAction("ClientRequests").WithSuccess(AswaqnaDAL.Resources.Labels.Success,AswaqnaDAL.Resources.Messages.SavedSuccessfully);
        }

        //public IActionResult UserRequestEdit(int id)
        //{
        //    //id is RequestId
        //    var Request = requests.Find(id);
        //    if (Request != null)
        //    {
        //        decimal RequestTotal = 0;
        //        foreach (var item in Request.RequestDetails)
        //        {
        //            RequestTotal += item.Total;
        //        }
        //        ViewBag.RequestTotal = RequestTotal;
                
        //        TempData["state"] = Request.State;
                
                
        //        return View(Request);
        //    }
        //    else
        //    {
        //        return RedirectToAction("UserRequests").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
        //    }
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult UserRequestEdit(Requests Request)
        //{
        //    try
        //    {
        //        requests.Update(Request);
        //        string previousState = TempData["state"] as string;
        //        if (previousState != "تم الالغاء" && Request.State == "تم الالغاء")
        //        {
        //            var RequestDetailsList = requestDetails.FindList(Request.Id);
        //            foreach (var item in RequestDetailsList)
        //            {
        //                //to change total Quantity of product
        //                var ProdData = productData.List().Where(p => p.ProdOrServId == item.ProdOrServId
        //                && p.ClientId == item.ClientId && p.ProductField.Field.Name == "الكمية").FirstOrDefault();

        //                //ProdData.Value = ProdData.Value + item.Quantity;
        //                productData.Update(ProdData);
        //                item.State = "تم الالغاء";
        //                requestDetails.Update(item);

        //            }
        //        }
        //        else if (Request.State == "تم التنفيذ")
        //        {
        //            var RequestDetailsList = requestDetails.FindList(Request.Id);
        //            foreach (var item in RequestDetailsList)
        //            {
        //                item.State = "تم التنفيذ";
        //                requestDetails.Update(item);
        //            }
        //        }
                
        //         return RedirectToAction("UserRequests").WithSuccess("احسنت !!", "تم التعديل بنجاح");
        //    }
        //    catch (Exception ex)
        //    {
        //        return RedirectToAction("UserRequests").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
        //    }

        //}
    }
}
