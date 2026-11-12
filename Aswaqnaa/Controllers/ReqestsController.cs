using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Aswaqnaa.Extensions;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aswaqnaa.Controllers
{
    [NonController]
    public class ReqestsController : Controller
    {

        private readonly IRepository<Requests> requestsRepository;
        private readonly IRepository<RequestDetails> requestDetailsRepository;
        private readonly IRequestDetailsRepository clientRequestDetailsRepository;
        private readonly IRepository<AppUsers> usersRepository;
        private readonly IRepository<Clients> clientsRepository;
        private readonly IRepository<ProductsOrServices> ProdOrServRepository;
        private readonly IRatingRepository ratingRepository;
        private readonly IRepository<Rating> ratingIRepository;
        private readonly IRepository<ProductData> productsdataRepository;

        public ReqestsController(IRepository<Requests> Requests, IRepository<RequestDetails> RequestDetails,
            IRequestDetailsRepository ClientRequestDetails, IRepository<AppUsers> Users, IRepository<Clients> Clients,
            IRepository<ProductsOrServices> _ProdOrServRepository,IRatingRepository _ratingRepository,
            IRepository<Rating> ratingIRepository, IRepository<ProductData> _productsdataRepository)
        {
            requestsRepository = Requests;
            requestDetailsRepository = RequestDetails;
            clientRequestDetailsRepository = ClientRequestDetails;
            usersRepository = Users;
            clientsRepository = Clients;
            ProdOrServRepository = _ProdOrServRepository;
            ratingRepository = _ratingRepository;
            this.ratingIRepository = ratingIRepository;
            productsdataRepository = _productsdataRepository;
        }
        public IActionResult Requests()
        {

            //the User Should Login First 
            //Then Get All Requests That The User Made
            // AppUsers LoginedUSer = HttpContext.Session.GetObject<AppUsers>("LoginedUser");
            var LoginUserId = User.Claims.Where(c => c.Type == ClaimTypes.PrimarySid)
                             .Select(c => c.Value).SingleOrDefault();
            if (string.IsNullOrEmpty(LoginUserId))
            {
                return RedirectToAction("Login","Login");
            }
            
            List<Requests> requests = requestsRepository.FindList(int.Parse(LoginUserId));
            List<UserRequestInTotalViewModel> UserRequestTotalList = new List<UserRequestInTotalViewModel>();
            foreach (var  item in requests)
            {
                decimal RequestTotal = 0;
                foreach (var d in item.RequestDetails)
                {
                    RequestTotal = RequestTotal+d.Total;
                    //d.Client = clientsRepository.Find((int)d.ClientId);
                    //d.ProdOrServ = ProdOrServRepository.Find(d.ProdOrServId);
                    //d.Client.User = usersRepository.Find((int)d.Client.UserId);
                }
                UserRequestInTotalViewModel UserRequestTotal = new UserRequestInTotalViewModel
                {
                    Id=item.Id,
                    Date=item.Date,
                    State=item.State,
                    Total= RequestTotal
                };
                UserRequestTotalList.Add(UserRequestTotal);
            }

            return View(UserRequestTotalList);
        }

        public IActionResult UserRequestDetails(int Id)
        {
            List<RequestDetails> requestDetail = requestDetailsRepository.FindList(Id);
            foreach (var item in requestDetail)
            {
                if (item.State != "تم التنفيذ" && item.Request.State != "تم الالغاء")
                {
                    ViewBag.DisplayCancelButton = true;
                }
            }

            ViewBag.RequestId = Id;
            return View(requestDetail);
        }

        public IActionResult UserCanceledReuest( int Id)
        {
            var Request = requestsRepository.Find(Id);
            var RequestDetailsList = requestDetailsRepository.FindList(Id);
            foreach (var item in RequestDetailsList)
            {
                //to change total Quantity of product
                var ProdData = productsdataRepository.List().Where(p => p.ProdOrServId == item.ProdOrServId
                && p.ClientId == item.ClientId && p.ProductField.Field.Name == "الكمية").FirstOrDefault();

                //ProdData.Value = ProdData.Value + item.Quantity;
                productsdataRepository.Update(ProdData);

                item.State = "تم الالغاء";
                requestDetailsRepository.Update(item);
            }
            Request.State = "تم الالغاء";
            requestsRepository.Update(Request);
            return RedirectToAction("Requests").WithWarning("تم !!", "الغاء الطلب");
        }
        public IActionResult ClientReceivedRequest(int detailID)
        {
            var data = new { ok = false, Message = "" };
            try{

                RequestDetails Detail = requestDetailsRepository.Find(detailID);
                Detail.ReceiverSign = true;
                requestDetailsRepository.Update(Detail);
                data = new { ok = true, Message = "شكرا لتعاملكم معنا" };
                return Json(data);
            }catch(Exception ex)
            {
                data = new { ok = false, Message = "حدث خطأ" };
                return Json(data);
            }
        }

        //public IActionResult RateProduct(int ProductID,int ClientID,string Rating)
        //{
        // Rating ratingRow=ratingRepository.GetRatingRow(ClientID,ProductID);
        //    var data = new { ok = false, Message = "" };

        //    //اضافة ريكورد جديد للتقييم المنتج مع العميل
        //    if (ratingRow == null)
        //    {
        //        ratingRow=NewRatingRow(Rating,ratingRow,ClientID,ProductID);

        //        ratingIRepository.Add(ratingRow);

        //        data = new { ok = true, Message = "شكرا لتعاملكم معنا" };

        //        return Json(data);
        //    }
        //    else//تعديل تقيييم على منتتج مع عميل معين
        //    {
        //        ratingRow = UpdateRatingRow(Rating,ratingRow);

        //        ratingIRepository.Update(ratingRow);

        //        data = new { ok = true, Message = "شكرا لتعاملكم معنا" };

        //        return Json(data);

        //    }
        //}

        //public  Rating UpdateRatingRow(string Rating,Rating ratingRow) {

        //    switch (Rating)
        //    {
        //        case "bad":
        //            {
        //                ratingRow.Bad = ratingRow.Bad + 1;

        //                break;
        //            }
        //        case "pass":
        //            {

        //                ratingRow.Pass = ratingRow.Pass + 1;
        //                break;
        //            }
        //        case "good":
        //            {

        //                ratingRow.Good = ratingRow.Good + 1;
        //                break;
        //            }
        //        case "vgood":
        //            {

        //                ratingRow.VGood = ratingRow.VGood + 1;
        //                break;
        //            }
        //        case "excellent":
        //            {

        //                ratingRow.Excellent = ratingRow.Excellent + 1;
        //                break;
        //            }
        //    }
        //    return ratingRow;

        //}
        
        //public Rating NewRatingRow(string Rating, Rating ratingRow,int ClientID,int ProductID)
        //{
        //    switch (Rating)
        //    {
        //        case "bad":
        //            {
        //                ratingRow = new Rating() { ClientID = ClientID, ProductOrServeID = ProductID, Bad = 1, Good = 0, VGood = 0, Excellent = 0, Pass = 0 };

        //                break;
        //            }
        //        case "pass":
        //            {
        //                ratingRow = new Rating() { ClientID = ClientID, ProductOrServeID = ProductID, Bad = 0, Good = 0, VGood = 0, Excellent = 0, Pass = 1 };
        //                break;
        //            }
        //        case "good":
        //            {
        //                ratingRow = new Rating() { ClientID = ClientID, ProductOrServeID = ProductID, Bad = 0, Good = 1, VGood = 0, Excellent = 0, Pass = 0 };
        //                break;
        //            }
        //        case "vgood":
        //            {
        //                ratingRow = new Rating() { ClientID = ClientID, ProductOrServeID = ProductID, Bad = 0, Good = 0, VGood = 1, Excellent = 0, Pass = 0 };
        //                break;
        //            }
        //        case "excellent":
        //            {
        //                ratingRow = new Rating() { ClientID = ClientID, ProductOrServeID = ProductID, Bad = 0, Good = 0, VGood = 0, Excellent = 1, Pass = 0 };
        //                break;
        //            }

        //    }

        //    return ratingRow;
        //}


       //public IActionResult GetproductRating(int ProdOrServId,int ClientId)
       // {
       //     int sum = 0;
       //     var data =new{ ok = false, Rating = new RatingViewModel(), Message = "",sum= sum };
       //     try
       //     {
       //         Rating ratingRow = ratingRepository.GetRatingRow(ClientId, ProdOrServId);
       //         if (ratingRow == null)
       //         {
       //             data = new { ok = false, Rating = new RatingViewModel(), Message = "هذا المنتج غير مقيم" ,sum= sum };
       //             return Json(data);
       //         }
       //         else
       //         {
       //             sum = (int)(ratingRow.Bad + ratingRow.Good + ratingRow.VGood + ratingRow.Excellent);
       //             data = new { ok = true, Rating = new RatingViewModel { ID=ratingRow.ID,ClientID=ratingRow.ClientID,ProductOrServeID=ratingRow.ProductOrServeID
       //             ,Bad=ratingRow.Bad,Pass=ratingRow.Pass,Good=ratingRow.Good,VGood=ratingRow.VGood,Excellent=ratingRow.Excellent}, Message = "هذا المنتج غير مقيم" ,
       //             sum=sum};
       //             return Json(data);
       //         }
       //         }
       //     catch (Exception ex)
       //     {
       //         data = new { ok = false, Rating = new RatingViewModel(), Message = "هذا المنتج غير مقيم", sum = sum};
       //         return Json(data);
       //     }

       // }
    }
}