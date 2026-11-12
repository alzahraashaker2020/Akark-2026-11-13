using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.Help
{
    public static class PortalLogin
    {
        public static string Kind(ClaimsPrincipal user)=>user.IsInRole("Admin") || user.IsInRole("Supervisor")?"admin":user.IsInRole("Client") || user.IsInRole("ClientUser")?"merchant":user.IsInRole("User")?"user":"guest";
        public static string Name(string portal)=>portal=="admin"?Labels.PortalAdmin:portal=="merchant"?Labels.PortalMerchant:portal=="user"?Labels.PortalUser:Labels.PortalGuest;
        public static string Workspace(string portal)=>portal=="admin"?Labels.PortalAdminWorkspace:portal=="merchant"?Labels.PortalMerchantWorkspace:Labels.PortalUserWorkspace;
        public static string Landing(ClaimsPrincipal user)=>user.IsInRole("ClientUser")?"/Admin/ClientUser":Kind(user)=="admin"?(user.FindFirstValue("AdminLanding")??"/Admin/Home/Cpanel"):Kind(user)=="merchant"?"/Admin/Order/MyOrder":"/UserRequest";
        public static string AddPropertyUrl(ClaimsPrincipal user)=>user.IsInRole("Client") || user.IsInRole("Admin") || user.IsInRole("Supervisor")?"/Admin/Order/Create":user.IsInRole("ClientUser")?"/Admin/Order/MyOrder":"/Login/Login?portal=merchant&returnUrl=%2FAdmin%2FOrder%2FCreate";
        public static string Destination(Controller controller,ClaimsPrincipal user,string returnUrl)
        {
            if(!controller.Url.IsLocalUrl(returnUrl))return Landing(user);
            var path=Uri.UnescapeDataString(returnUrl).Split('?', '#')[0].TrimEnd('/');
            if(path.StartsWith("~/",StringComparison.Ordinal))path=path.Substring(1);
            // A public user may reach their saved properties/profile, but not merchant/admin screens.
            if(user.IsInRole("User") && path.StartsWith("/Admin",StringComparison.OrdinalIgnoreCase))
            {
                var saved=path.Equals("/Admin/SavedOrders/MySavedOrders",StringComparison.OrdinalIgnoreCase);
                var profile=path.Equals("/Admin/User/UserProfile",StringComparison.OrdinalIgnoreCase) || path.StartsWith("/Admin/User/UserProfile/",StringComparison.OrdinalIgnoreCase);
                if(!saved && !profile)return Landing(user);
            }
            if(path.Equals("/Login",StringComparison.OrdinalIgnoreCase) || path.Equals("/Login/Index",StringComparison.OrdinalIgnoreCase) || path.Equals("/Login/Login",StringComparison.OrdinalIgnoreCase) || path.Equals("/Admin/Home/AccessDenied",StringComparison.OrdinalIgnoreCase))return Landing(user);
            return returnUrl;
        }
        public static string Normalize(string portal)=>portal=="merchant"?"merchant":"user";
        public static void Prepare(Controller controller,string portal,string returnUrl)
        {controller.ViewData["Portal"]=portal;controller.ViewData["ReturnUrl"]=controller.Url.IsLocalUrl(returnUrl)?returnUrl:null;controller.ViewData["Title"]=portal=="merchant"?Labels.AddYourProperty:Labels.PortalSignIn+" — "+Name(portal);}
        public static async Task<IActionResult> Authenticate(Controller controller,ILoginRepository<AppUsers> login,IClientUserRepository staff,LoginViewModel model,string portal,string returnUrl)
        {
            Prepare(controller,portal,returnUrl);
            var view=portal=="admin"?"~/Areas/Admin/Views/Login/Login.cshtml":"~/Views/Login/Login.cshtml";
            if(portal!="admin" && string.IsNullOrWhiteSpace(model.UserName)){controller.ModelState.Remove(nameof(model.UserName));controller.ModelState.AddModelError(nameof(model.UserName),ValidationMessages.MobileRequired);}
            if(!controller.ModelState.IsValid)return controller.View(view,model);
            var guard=controller.HttpContext.RequestServices.GetRequiredService<LoginAttemptGuard>();
            var loginKey=portal=="admin"?model.UserName:AswaqnaDAL.Security.PhoneLogin.Normalize(model.UserName)??model.UserName;
            if(!guard.Allowed(controller.HttpContext,loginKey)){controller.Response.StatusCode=429;controller.ModelState.AddModelError(string.Empty,ValidationMessages.SecurityRateLimited);return controller.View(view,model);}
            var user=portal=="admin"?login.Find(model.UserName?.Trim(),model.Password):login.FindByPhone(model.UserName,model.Password,portal);
            var matches=user!=null && (portal=="admin"?(user.RoleId==1 || user.RoleId==4):portal=="merchant"?(user.RoleId==2 || user.RoleId==5):user.RoleId==3);
            if(!matches){guard.Failed(controller.HttpContext,loginKey);controller.ModelState.AddModelError(string.Empty,ValidationMessages.PortalInvalidLogin);return controller.View(view,model);}
            if(user.State!=true){controller.ModelState.AddModelError(string.Empty,ValidationMessages.PortalInactive);return controller.View(view,model);}
            if(user.RoleId==2 && staff.Resolve(user.Id)==null){controller.ModelState.AddModelError(string.Empty,ValidationMessages.PortalInactive);return controller.View(view,model);}
            var claims=new List<Claim>{new Claim(ClaimTypes.Name,user.UserName),new Claim(ClaimTypes.PrimarySid,user.Id.ToString()),new Claim(ClaimTypes.Role,user.Role.Name),new Claim("AccountSecurityStamp",user.SecurityStamp)};
            if(user.RoleId==5)
            {var actor=staff.Resolve(user.Id);if(actor?.Member==null){controller.ModelState.AddModelError(string.Empty,ValidationMessages.PortalInactive);return controller.View(view,model);}claims.Add(new Claim("ClientUserVersion",actor.Member.SessionVersion.ToString()));}
            var principal=new ClaimsPrincipal(new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme));
            if(user.RoleId==1||user.RoleId==4)((ClaimsIdentity)principal.Identity).AddClaim(new Claim("AdminLanding",controller.HttpContext.RequestServices.GetRequiredService<AdminAccess>().Landing(principal)));
            await controller.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal,new AuthenticationProperties{IsPersistent=model.RememberMe});
            var destination=Destination(controller,principal,returnUrl);
            if(user.RoleId==1||user.RoleId==4)destination=controller.HttpContext.RequestServices.GetRequiredService<AdminAccess>().SafeReturn(principal,destination);
            return controller.LocalRedirect(destination);
        }
    }
}
