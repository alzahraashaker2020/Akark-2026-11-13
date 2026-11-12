using Aswaqnaa.Help;
using AswaqnaBLL.Repository;
using System.Globalization;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aswaqnaa.Extensions.Alerts;
using Aswaqnaa.Extensions;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Threading;
using System.Web;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly ILoginRepository<AppUsers> loginUser;
        private readonly IRepository<AppUsers> users;
        private readonly IRepository<Industries> industries;
        private readonly IRepository<Clients> clients;
        private readonly IClientRepository client;
        private readonly IRepository<ClientType> clientTypes;
        private readonly AswaknaContext db;
        private readonly IRepository<FetureSubscription> packages;

        public LoginController(ILoginRepository<AppUsers> LoginUser,IRepository<AppUsers> Users,
            IRepository<Industries> Industries , IRepository<Clients> Clients,IClientRepository Client, IRepository<ClientType> clientTypes, AswaknaContext db, IRepository<FetureSubscription> packages)
        {
            loginUser = LoginUser;
            users = Users;
            industries = Industries;
            clients = Clients;
            client = Client;
            this.clientTypes = clientTypes;
            this.db = db; this.packages = packages;
        }

        [HttpGet]
        public IActionResult CreatNewUser()=>RedirectToAction("CreatNewUser","Login",new{area=""});
        [HttpPost]
        public IActionResult CreatNewUser(UserViewModel model)=>StatusCode(410,Messages.SecurityLegacyUnavailable);
        [HttpGet]
        public IActionResult CreatNewClient()=>RedirectToAction("CreatNewClient","Login",new{area=""});
        [HttpPost]
        public IActionResult CreatNewClient(ClientViewModel model)=>StatusCode(410,Messages.SecurityLegacyUnavailable);

        public IActionResult Login(string returnUrl,string portal="user")
        {PortalLogin.Prepare(this,"admin",returnUrl);return View(new LoginViewModel());}
        [HttpPost,Microsoft.AspNetCore.Mvc.ValidateAntiForgeryToken]
        public Task<IActionResult> Login(LoginViewModel model,string returnUrl,string portal="user")
        {return PortalLogin.Authenticate(this,loginUser,new ClientUserRepository(db),model,"admin",returnUrl);}

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Index","Login",new{area=""});
        }

        private void PrepareClientForm()
        {
            ViewBag.PackagePlans=db.FetureSubscriptions.Where(p=>p.IsConfigured && p.State).ToList();

            ViewBag.Industries = industries.List();
            ViewBag.ClientTypes = new SelectList(clientTypes.List().Where(t => t.State), "Id",
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "Name" : "NameEn");
            ViewBag.feture = packages.List();
            ViewBag.CurrentDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}