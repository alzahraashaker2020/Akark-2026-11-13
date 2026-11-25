using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Aswaqnaa.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using AswaqnaDAL.ViewModels;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRepository<AppUsers> appUsers;
        private readonly IRepository<Clients> clients;
        private readonly IClientRepository client;
        private readonly IUserRequest userRequest;
        private readonly IRepository<Orders> orders;

        public HomeController(ILogger<HomeController> logger,IRepository<AppUsers> AppUsers,
            IRepository<Clients> Clients,IClientRepository Client,IUserRequest userRequest,IRepository<Orders> Orders)
        {
            _logger = logger;
            appUsers = AppUsers;
            clients = Clients;
            client = Client;
            this.userRequest = userRequest;
            orders = Orders;
        }

        [HttpGet]
        [Authorize(Roles ="Admin,Supervisor")]
        public IActionResult Cpanel([FromServices]AswaknaContext db)
        {
            var day=DateTime.Now.Date;var tomorrow=day.AddDays(1);
            var req=db.UserRequests.GroupBy(x=>1).Select(g=>new{Total=g.Count(),Today=g.Count(x=>x.SendedOn>=day && x.SendedOn<tomorrow)}).FirstOrDefault();
            var merchants=db.Clients.GroupBy(x=>1).Select(g=>new{Total=g.Count(),Today=g.Count(x=>x.SubscrDate>=day && x.SubscrDate<tomorrow)}).FirstOrDefault();
            var users=db.AppUsers.Where(x=>x.RoleId==3).GroupBy(x=>1).Select(g=>new{Total=g.Count(),Today=g.Count(x=>x.SubscrDate>=day && x.SubscrDate<tomorrow)}).FirstOrDefault();
            var listings=db.Orders.GroupBy(x=>1).Select(g=>new{Total=g.Count(),Today=g.Count(x=>x.DateIn>=day && x.DateIn<tomorrow)}).FirstOrDefault();
            ViewBag.ListingViews=db.ListingViews.LongCount();ViewBag.ListingViewsToday=db.ListingViews.Where(v=>v.Day==DateTime.UtcNow.Date).LongCount();
            ViewBag.TodayRequest=req?.Today??0;ViewBag.TodayClients=merchants?.Today??0;ViewBag.TodayUser=users?.Today??0;ViewBag.TodayOrder=listings?.Today??0;
            return View(new CpanelVModelcs{RequestCount=req?.Total??0,ClientsCount=merchants?.Total??0,UserCount=users?.Total??0,OrderCount=listings?.Total??0});
        }

        [Authorize,HttpGet]
        public IActionResult Index()=>LocalRedirect(Aswaqnaa.Help.PortalLogin.Landing(User));

        [AllowAnonymous, HttpGet]
        [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
        public IActionResult AccessDenied(){Response.StatusCode=403;return View();}
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
