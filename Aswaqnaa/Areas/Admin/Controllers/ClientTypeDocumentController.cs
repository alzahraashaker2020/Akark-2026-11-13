using System;
using System.Globalization;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ClientTypeDocumentController : Controller
    {
        private readonly IRepository<ClientTypeDocument> requirements;
        private readonly IRepository<ClientType> clientTypes;
        private readonly IRepository<DocumentType> documentTypes;
        private readonly ILogger<ClientTypeDocumentController> logger;
        public ClientTypeDocumentController(IRepository<ClientTypeDocument> requirements, IRepository<ClientType> clientTypes,
            IRepository<DocumentType> documentTypes, ILogger<ClientTypeDocumentController> logger)
        { this.requirements = requirements; this.clientTypes = clientTypes; this.documentTypes = documentTypes; this.logger = logger; }
        public IActionResult Index(int? clientTypeId)
        {
            var list = clientTypeId.HasValue ? requirements.FindList(clientTypeId.Value) : requirements.List();
            return View(list);
        }
        public IActionResult Create(int? clientTypeId)
        { Prepare(); return View(new ClientTypeDocument { ClientTypeId = clientTypeId ?? 0 }); }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("ClientTypeId,DocumentTypeId,IsRequired,MinFiles,MaxFiles,MaxFileSizeMB,AllowImages,AllowPdf,RequireExpiryDate,State")] ClientTypeDocument model)
        {
            Prepare(); ValidateRule(model, null);
            if (!ModelState.IsValid) return View(model);
            try { requirements.Add(model); return Saved(); }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }
        public IActionResult Details(int id)
        { var item = requirements.Find(id); if (item == null) return NotFound(); return View(item); }
        public IActionResult Edit(int id)
        { var item = requirements.Find(id); if (item == null) return NotFound(); Prepare(item); return View(item); }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Id,ClientTypeId,DocumentTypeId,IsRequired,MinFiles,MaxFiles,MaxFileSizeMB,AllowImages,AllowPdf,RequireExpiryDate,State")] ClientTypeDocument model)
        {
            if (id != model.Id) return BadRequest();
            var item = requirements.Find(id); if (item == null) return NotFound();
            Prepare(item); ValidateRule(model, item);
            if (!ModelState.IsValid) return View(model);
            try
            {
                item.ClientTypeId = model.ClientTypeId; item.DocumentTypeId = model.DocumentTypeId;
                item.IsRequired = model.IsRequired; item.MinFiles = model.MinFiles; item.MaxFiles = model.MaxFiles;
                item.MaxFileSizeMB = model.MaxFileSizeMB; item.AllowImages = model.AllowImages;
                item.AllowPdf = model.AllowPdf; item.RequireExpiryDate = model.RequireExpiryDate; item.State = model.State;
                requirements.Update(item); return Saved();
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }
        public IActionResult Delete(int id)
        { var item = requirements.Find(id); if (item == null) return NotFound(); return View(item); }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed([FromRoute] int id)
        {
            var item = requirements.Find(id); if (item == null) return NotFound();
            try { requirements.Delete(id); TempData["RequirementMessage"] = Messages.DeactivatedSuccessfully; return RedirectToAction(nameof(Index)); }
            catch (Exception ex) { SaveError(ex); return View("Delete", item); }
        }
        private IActionResult Saved()
        { TempData["RequirementMessage"] = Messages.SavedSuccessfully; return RedirectToAction(nameof(Index)); }
        private void Prepare(ClientTypeDocument current = null)
        {
            var field = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "Name" : "NameEn";
            ViewBag.ClientTypes = new SelectList(clientTypes.List().Where(t => t.State || t.Id == current?.ClientTypeId), "Id", field);
            ViewBag.DocumentTypes = new SelectList(documentTypes.List().Where(t => t.State || t.Id == current?.DocumentTypeId), "Id", field);
        }
        private void ValidateRule(ClientTypeDocument model, ClientTypeDocument current)
        {
            var clientType = clientTypes.Find(model.ClientTypeId); var documentType = documentTypes.Find(model.DocumentTypeId);
            if (clientType == null || documentType == null || (!clientType.State && model.ClientTypeId != current?.ClientTypeId)
                || (!documentType.State && model.DocumentTypeId != current?.DocumentTypeId))
                ModelState.AddModelError(string.Empty, ValidationMessages.InvalidDocumentReferences);
            if (model.MinFiles > model.MaxFiles) ModelState.AddModelError(nameof(model.MinFiles), ValidationMessages.InvalidFileCount);
            if (!model.AllowImages && !model.AllowPdf) ModelState.AddModelError(nameof(model.AllowImages), ValidationMessages.SelectFileFormat);
            if (requirements.FindList(model.ClientTypeId).Any(r => r.Id != model.Id && r.DocumentTypeId == model.DocumentTypeId))
                ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateDocumentRequirement);
        }
        private void SaveError(Exception ex)
        {
            logger.LogError(ex, "Could not save document requirement.");
            var duplicate = ex is DbUpdateException && ex.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627);
            ModelState.AddModelError(string.Empty, duplicate ? ValidationMessages.DuplicateDocumentRequirement : Messages.SaveFailed);
        }
    }
}
