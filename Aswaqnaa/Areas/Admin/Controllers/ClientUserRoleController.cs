using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ClientUserRoleController : Controller
    {
        private readonly IRepository<ClientUserRole> clientUserRoles;
        private readonly ILogger<ClientUserRoleController> logger;
        public ClientUserRoleController(IRepository<ClientUserRole> clientUserRoles, ILogger<ClientUserRoleController> logger)
        { this.clientUserRoles = clientUserRoles; this.logger = logger; }

        public IActionResult Index() { return View(clientUserRoles.List()); }
        public IActionResult Details(int id)
        {
            var item = clientUserRoles.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }
        public IActionResult Create() { return View(new ClientUserRole()); }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,NameEn,State,CanManageUsers,CanManageOrders,CanManageDocuments,CanManagePromotions,CanManageInterests")] ClientUserRole model)
        {
            Normalize(model);
            if (!ModelState.IsValid) return View(model);
            if (Duplicate(model))
            { ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateClientUserRole); return View(model); }
            try
            {
                clientUserRoles.Add(new ClientUserRole { Name = model.Name, NameEn = model.NameEn, State = model.State, CanManageUsers = model.CanManageUsers, CanManageOrders = model.CanManageOrders, CanManageDocuments = model.CanManageDocuments, CanManagePromotions=model.CanManagePromotions, CanManageInterests=model.CanManageInterests });
                TempData["ClientUserRoleMessage"] = Messages.SavedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }

        public IActionResult Edit(int id)
        {
            var item = clientUserRoles.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Id,Name,NameEn,State,CanManageUsers,CanManageOrders,CanManageDocuments,CanManagePromotions,CanManageInterests")] ClientUserRole model)
        {
            if (id != model.Id) return BadRequest();
            var item = clientUserRoles.Find(id);
            if (item == null) return NotFound();
            Normalize(model);
            if (!ModelState.IsValid) return View(model);
            if (Duplicate(model))
            { ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateClientUserRole); return View(model); }
            try
            {
                item.Name = model.Name; item.NameEn = model.NameEn; item.State = model.State; item.CanManageUsers = model.CanManageUsers; item.CanManageOrders = model.CanManageOrders; item.CanManageDocuments = model.CanManageDocuments;item.CanManagePromotions=model.CanManagePromotions;item.CanManageInterests=model.CanManageInterests;
                clientUserRoles.Update(item);
                TempData["ClientUserRoleMessage"] = Messages.SavedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }

        public IActionResult Delete(int id)
        {
            var item = clientUserRoles.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = clientUserRoles.Find(id);
            if (item == null) return NotFound();
            try
            {
                clientUserRoles.Delete(id);
                TempData["ClientUserRoleMessage"] = Messages.DeactivatedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View("Delete", item); }
        }

        private static void Normalize(ClientUserRole model)
        { model.Name = model.Name?.Trim(); model.NameEn = model.NameEn?.Trim(); }
        private bool Duplicate(ClientUserRole model)
        {
            return clientUserRoles.List().Any(c => c.Id != model.Id &&
                (string.Equals(c.Name, model.Name, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(c.NameEn, model.NameEn, StringComparison.OrdinalIgnoreCase)));
        }
        private void SaveError(Exception ex)
        {
            logger.LogError(ex, "Could not save team role.");
            var duplicate = ex is DbUpdateException && ex.InnerException is SqlException sql
                && (sql.Number == 2601 || sql.Number == 2627);
            ModelState.AddModelError(string.Empty, duplicate
                ? ValidationMessages.DuplicateClientUserRole : Messages.SaveFailed);
        }
    }
}
