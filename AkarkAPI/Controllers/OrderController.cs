using AswaqnaBLL.Repository;
using AswaqnaDAL.Resources;
using System.ComponentModel.DataAnnotations;
using APIServices.IRepositories;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.OData.Query;
using AkarkAPI.Model;
using Microsoft.AspNetCore.Hosting;
using System.Net;
using System.IO;
using Aswaqnaa.Help;

namespace AkarkAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {
        Helper helper = new Helper();
        private IRepositoryWrapper _repowrapper;
        private readonly AswaknaContext db;
        public static IWebHostEnvironment _webHostEnvironment;

        public OrderController(IRepositoryWrapper _repowrapper, AswaknaContext db , IWebHostEnvironment webHostEnvironment)
        {
            this._repowrapper = _repowrapper;
            this.db = db;
            _webHostEnvironment = webHostEnvironment;
        }
        [Route("GetAllOrderByCondationSearch")]
        [EnableQuery(PageSize=50,MaxTop=100,AllowedQueryOptions=AllowedQueryOptions.Filter|AllowedQueryOptions.OrderBy|AllowedQueryOptions.Skip|AllowedQueryOptions.Top|AllowedQueryOptions.Count|AllowedQueryOptions.Select)]
        [HttpGet]
        public IEnumerable<AswaqnaDAL.ViewModels.OrderViewModel> GetAllOrderByCondationSearch( int? Gover_Id, int? city_Id, int? Area_Id, int? Category_Id, int? Product_Id, int? Type_Id, string MinPrice, string MaxPrice)
        {

            var orders = _repowrapper._order.getOrderByQstringparameters(Gover_Id, city_Id, Area_Id, Category_Id, Product_Id, Type_Id, MinPrice, MaxPrice);
            return (orders);
        }


        [Route("GetAllOrderById/{id}")]
        [EnableQuery(PageSize=50,MaxTop=100,AllowedQueryOptions=AllowedQueryOptions.Filter|AllowedQueryOptions.OrderBy|AllowedQueryOptions.Skip|AllowedQueryOptions.Top|AllowedQueryOptions.Count|AllowedQueryOptions.Select)]
        [HttpGet]
        public IActionResult GetAllOrderById(int id)
        {

            var orderDetails=new ClientSubscriptionRepository(db).VisibleOrders().Where(o => o.Id == id).FirstOrDefault();
            if (orderDetails != null) {

                return Ok(_repowrapper._order.getOrderBy(id));
            }

            else
            {
                return NotFound();
            }
        }

        [Route("GetOrderByUser/{userid}")]
        [EnableQuery(PageSize=50,MaxTop=100,AllowedQueryOptions=AllowedQueryOptions.Filter|AllowedQueryOptions.OrderBy|AllowedQueryOptions.Skip|AllowedQueryOptions.Top|AllowedQueryOptions.Count|AllowedQueryOptions.Select)]
        [HttpGet]
        public IActionResult GetOrderByUser( int userid)
        {

            var CheckedCLientID = _repowrapper._appusers.FindByCondition(o => o.Id == userid).FirstOrDefault();
            
            if (CheckedCLientID != null) {
                var ClientOrder = new ClientSubscriptionRepository(db).VisibleOrders().Where(x => x.User_Id == userid).Include(q => q.Areaes)
                                .ThenInclude(q => q.City)
                                .ThenInclude(q => q.Governorates)
                                .ThenInclude(q => q.Country)
                                .Include(q => q.ProductsOrServices)
                                .ThenInclude(q => q.Category)
                                .Include(q => q.AppUsers)
                                .Include(q => q.Image_Orders)
                                .Include(q => q.TypeOfOrder)
                                .Select(q => helper.selectOrderViewModel(q)).ToList();
                if (ClientOrder.Count > 0)
                {
                    return Ok(ClientOrder);
                }

                return StatusCode(404, "No Order Found By This Client");

            }

            else
                return StatusCode(404, "Client Not Found");

        }



        [Route("GetOrderByState/{State}")]
        [EnableQuery(PageSize=50,MaxTop=100,AllowedQueryOptions=AllowedQueryOptions.Filter|AllowedQueryOptions.OrderBy|AllowedQueryOptions.Skip|AllowedQueryOptions.Top|AllowedQueryOptions.Count|AllowedQueryOptions.Select)]
        [HttpGet]
        public IActionResult GetOrderByState(bool state)
        {
                var Orderbystate = new ClientSubscriptionRepository(db).VisibleOrders().Where(x => x.State == state).Include(q => q.Areaes)
                                .ThenInclude(q => q.City)
                                .ThenInclude(q => q.Governorates)
                                .ThenInclude(q => q.Country)
                                .Include(q => q.ProductsOrServices)
                                .ThenInclude(q => q.Category)
                                .Include(q => q.AppUsers)
                                .Include(q => q.Image_Orders)
                                .Include(q => q.TypeOfOrder)
                                .Select(q => helper.selectOrderViewModel(q)).ToList();
            return Ok(Orderbystate);
        }




        [Route("AddOrderByIdandUser")]
        [HttpPost]
        public object AddOrderByIdandUser([FromBody] OrderViewModelToApi model)
        {return SaveListing(model,true);}
        [Route("EditOrderByIdandUser")]
        [HttpPost]
        public object EditOrderByIdandUser([FromBody] OrderViewModelToApi model)
        {return SaveListing(model,false);}
        private IActionResult SaveListing(OrderViewModelToApi model,bool creating)
        {return StatusCode(410,new{Message=Messages.SecurityLegacyUnavailable});}
        // [Route("api/DrawImage_FromServer"), HttpGet]
        //public byte[] DrawImage_FromServer(string imgurl)
        // {


        //     string url = _webHostEnvironment.WebRootPath + (@"\uploades\") + imgurl;
        //     WebClient wc = new WebClient();
        //     byte[] bytes = wc.DownloadData(url);
        //     MemoryStream ms = new MemoryStream(bytes);
        //     System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
        //     return bytes;
        // }

        // [Route("api/DrawImage_ToServer"), HttpPost]
        // public string DrawImage_ToServer([FromForm] byte[] img, string filename)
        // {

        //     try
        //     {
        //         if (img.Length > 0)
        //         {
        //             var path = _webHostEnvironment.WebRootPath + Aswaqnaa

        //             //var path = "http://talabatk.maxsystem-eg.com/uploades/";


        //             string FullBath = path + filename;
        //             byte[] myImage = new byte[0];
        //             myImage = (byte[])img.ToArray();
        //             var file = System.IO.Path.Combine(_webHostEnvironment.WebRootPath, (@"uploades\"));
        //             MemoryStream ms = new MemoryStream(myImage);
        //             FileStream fs = new FileStream(file + filename, FileMode.Create);

        //             ms.WriteTo(fs);
        //             ms.Close();
        //             fs.Close();
        //             fs.Dispose();
        //             return "OK" + " " + file;
        //         }
        //         else
        //         {
        //             return "Not Uploaded.";
        //         }

        //     }
        //     catch (Exception ex)
        //     {
        //         return ex.Message.ToString() + " " + img;
        //     }
        // }
    }
}
