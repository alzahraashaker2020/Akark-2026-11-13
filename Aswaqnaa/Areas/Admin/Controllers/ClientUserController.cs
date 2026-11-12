using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Client,ClientUser")]
    [ClientUserAccess]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class ClientUserController : Controller
    {
        private readonly IClientSubscriptionRepository subscriptions;
        private readonly IClientUserRepository users;
        private readonly IRepository<ClientUserRole> roles;
        private readonly ILogger<ClientUserController> logger;
        public ClientUserController(IClientUserRepository users,IRepository<ClientUserRole> roles,ILogger<ClientUserController> logger,IClientSubscriptionRepository subscriptions)
        { this.subscriptions=subscriptions;this.users=users;this.roles=roles;this.logger=logger; }
        private ClientUserContext Actor(int? clientId)
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var userId))return null;
            var actor=users.Resolve(userId,User.IsInRole("Admin"),clientId);
            if(actor!=null && !actor.IsAdmin && clientId.HasValue && clientId!=actor.Client.Id)return null;
            return actor;
        }
        public IActionResult Index(int? clientId)
        {
            var actor=Actor(clientId);if(actor==null)return NotFound();
            var members=users.List(actor.Client.Id).Where(m=>actor.CanManageUsers || m.UserId==actor.UserId).ToList();
            return View(new ClientUserListViewModel{Context=actor,Members=members,AllowedMemberIds=members.Where(m=>subscriptions.IsMemberAllowed(actor.Client.Id,m.Id)).Select(m=>m.Id).ToHashSet()});
        }
        public IActionResult Create(int clientId)
        {var actor=Actor(clientId);if(actor==null || !actor.CanManageUsers)return Forbid();Prepare(actor);return View(new ClientUserViewModel{ClientId=actor.Client.Id});}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("ClientId,UserName,RealName,Email,Phone,ClientUserRoleId,NewPassword,ConfirmPassword,State")]ClientUserViewModel model)
        {
            var actor=Actor(model.ClientId);if(actor==null || !actor.CanManageUsers)return Forbid();Prepare(actor);
            if(string.IsNullOrEmpty(model.NewPassword))ModelState.AddModelError(nameof(model.NewPassword),ValidationMessages.TeamValueRequired);
            if(!ModelState.IsValid)return View(model);
            try{users.Add(actor,model);TempData["TeamMessage"]=Messages.SavedSuccessfully;return RedirectToAction(nameof(Index),new{clientId=actor.Client.Id});}
            catch(Exception ex){SaveError(ex);return View(model);}
        }
        public IActionResult Edit(int id)
        {
            var member=users.Find(id);if(member==null)return NotFound();var actor=Actor(member.ClientId);
            if(actor==null || !actor.CanManageUsers || member.UserId==actor.UserId || (!actor.IsOwner && !actor.IsAdmin && !users.CanAssign(actor,member.ClientUserRole)))return Forbid();
            Prepare(actor);return View(Model(member));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id,[Bind("Id,ClientId,RowVersion,UserName,RealName,Email,Phone,ClientUserRoleId,NewPassword,ConfirmPassword,State")]ClientUserViewModel model)
        {
            if(id!=model.Id)return BadRequest();var member=users.Find(id);if(member==null)return NotFound();var actor=Actor(member.ClientId);
            if(actor==null || !actor.CanManageUsers || model.ClientId!=member.ClientId || member.UserId==actor.UserId)return Forbid();
            Prepare(actor);model.UserName=member.User.UserName;ModelState.Remove(nameof(model.UserName));
            var version=Version(model.RowVersion);if(!ModelState.IsValid)return View(model);
            try{users.Update(actor,model,version);TempData["TeamMessage"]=Messages.SavedSuccessfully;return RedirectToAction(nameof(Index),new{clientId=actor.Client.Id});}
            catch(Exception ex){SaveError(ex);return View(model);}
        }
        public IActionResult Delete(int id)
        {
            var member=users.Find(id);if(member==null)return NotFound();var actor=Actor(member.ClientId);
            if(actor==null || !actor.CanManageUsers || member.UserId==actor.UserId || (!actor.IsOwner && !actor.IsAdmin && !users.CanAssign(actor,member.ClientUserRole)))return Forbid();
            return View(Model(member));
        }
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed([FromRoute]int id,string rowVersion)
        {
            var member=users.Find(id);if(member==null)return NotFound();var actor=Actor(member.ClientId);
            if(actor==null || !actor.CanManageUsers || member.UserId==actor.UserId)return Forbid();var version=Version(rowVersion);
            if(!ModelState.IsValid)return View("Delete",Model(member));
            try{users.Deactivate(actor,id,version);TempData["TeamMessage"]=Messages.DeactivatedSuccessfully;return RedirectToAction(nameof(Index),new{clientId=actor.Client.Id});}
            catch(Exception ex){SaveError(ex);return View("Delete",Model(member));}
        }
        private byte[] Version(string value)
        {try{var bytes=Convert.FromBase64String(value??"");if(bytes.Length!=8)throw new FormatException();return bytes;}catch(FormatException){ModelState.AddModelError(string.Empty,ValidationMessages.TeamConcurrency);return null;}}
        private void Prepare(ClientUserContext actor)
        {ViewBag.TeamRoles=new SelectList(roles.List().Where(r=>users.CanAssign(actor,r)),"Id",CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ar"?"Name":"NameEn");}
        private static ClientUserViewModel Model(ClientUsers m)
        {return new ClientUserViewModel{Id=m.Id,ClientId=m.ClientId,UserName=m.User.UserName,RealName=m.User.RealName,Email=m.User.Email,Phone=m.User.Phone,ClientUserRoleId=m.ClientUserRoleId,State=m.State,RowVersion=Convert.ToBase64String(m.RowVersion)};}
        private void SaveError(Exception ex)
        {logger.LogError(ex,"Could not save merchant team member.");ModelState.AddModelError(string.Empty,ex is ValidationException?ex.Message:ex is DbUpdateConcurrencyException?ValidationMessages.TeamConcurrency:Messages.SaveFailed);}
    }
}
