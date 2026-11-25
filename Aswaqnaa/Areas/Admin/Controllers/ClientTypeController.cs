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
    public class ClientTypeController : Controller
    {
        private readonly IRepository<ClientType> clientTypes;
        private readonly ILogger<ClientTypeController> logger;
        public ClientTypeController(IRepository<ClientType> clientTypes, ILogger<ClientTypeController> logger)
        { this.clientTypes = clientTypes; this.logger = logger; }

        public IActionResult Index() { return View(clientTypes.List()); }
        public IActionResult Details(int id)
        {
            var item = clientTypes.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }
        public IActionResult Create() { return View(new ClientType()); }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,NameEn,State,AllowFreePlan")] ClientType model)
        {
            Normalize(model);
            if (!ModelState.IsValid) return View(model);
            if (Duplicate(model))
            { ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateClientType); return View(model); }
            try
            {
                clientTypes.Add(new ClientType { Name = model.Name, NameEn = model.NameEn, State = model.State, AllowFreePlan = model.AllowFreePlan });
                TempData["ClientTypeMessage"] = Messages.SavedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }

        public IActionResult Edit(int id)
        {
            var item = clientTypes.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Id,Name,NameEn,State,AllowFreePlan")] ClientType model)
        {
            if (id != model.Id) return BadRequest();
            var item = clientTypes.Find(id);
            if (item == null) return NotFound();
            Normalize(model);
            if (!ModelState.IsValid) return View(model);
            if (Duplicate(model))
            { ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateClientType); return View(model); }
            try
            {
                item.Name = model.Name; item.NameEn = model.NameEn; item.State = model.State; item.AllowFreePlan = model.AllowFreePlan;
                clientTypes.Update(item);
                TempData["ClientTypeMessage"] = Messages.SavedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }

        public IActionResult Delete(int id)
        {
            var item = clientTypes.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = clientTypes.Find(id);
            if (item == null) return NotFound();
            try
            {
                clientTypes.Delete(id);
                TempData["ClientTypeMessage"] = Messages.DeactivatedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View("Delete", item); }
        }

        private static void Normalize(ClientType model)
        { model.Name = model.Name?.Trim(); model.NameEn = model.NameEn?.Trim(); }
        private bool Duplicate(ClientType model)
        {
            return clientTypes.List().Any(c => c.Id != model.Id &&
                (string.Equals(c.Name, model.Name, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(c.NameEn, model.NameEn, StringComparison.OrdinalIgnoreCase)));
        }
        private void SaveError(Exception ex)
        {
            logger.LogError(ex, "Could not save merchant type.");
            var duplicate = ex is DbUpdateException && ex.InnerException is SqlException sql
                && (sql.Number == 2601 || sql.Number == 2627);
            ModelState.AddModelError(string.Empty, duplicate
                ? ValidationMessages.DuplicateClientType : Messages.SaveFailed);
        }
    }
}
