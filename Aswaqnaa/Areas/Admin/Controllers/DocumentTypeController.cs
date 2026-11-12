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
    public class DocumentTypeController : Controller
    {
        private readonly IRepository<DocumentType> documentTypes;
        private readonly ILogger<DocumentTypeController> logger;
        public DocumentTypeController(IRepository<DocumentType> documentTypes, ILogger<DocumentTypeController> logger)
        { this.documentTypes = documentTypes; this.logger = logger; }

        public IActionResult Index() { return View(documentTypes.List()); }
        public IActionResult Details(int id)
        {
            var item = documentTypes.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }
        public IActionResult Create() { return View(new DocumentType()); }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,NameEn,State")] DocumentType model)
        {
            Normalize(model);
            if (!ModelState.IsValid) return View(model);
            if (Duplicate(model))
            { ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateDocumentType); return View(model); }
            try
            {
                documentTypes.Add(new DocumentType { Name = model.Name, NameEn = model.NameEn, State = model.State });
                TempData["DocumentTypeMessage"] = Messages.SavedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }

        public IActionResult Edit(int id)
        {
            var item = documentTypes.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Id,Name,NameEn,State")] DocumentType model)
        {
            if (id != model.Id) return BadRequest();
            var item = documentTypes.Find(id);
            if (item == null) return NotFound();
            Normalize(model);
            if (!ModelState.IsValid) return View(model);
            if (Duplicate(model))
            { ModelState.AddModelError(string.Empty, ValidationMessages.DuplicateDocumentType); return View(model); }
            try
            {
                item.Name = model.Name; item.NameEn = model.NameEn; item.State = model.State;
                documentTypes.Update(item);
                TempData["DocumentTypeMessage"] = Messages.SavedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View(model); }
        }

        public IActionResult Delete(int id)
        {
            var item = documentTypes.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = documentTypes.Find(id);
            if (item == null) return NotFound();
            try
            {
                documentTypes.Delete(id);
                TempData["DocumentTypeMessage"] = Messages.DeactivatedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) { SaveError(ex); return View("Delete", item); }
        }

        private static void Normalize(DocumentType model)
        { model.Name = model.Name?.Trim(); model.NameEn = model.NameEn?.Trim(); }
        private bool Duplicate(DocumentType model)
        {
            return documentTypes.List().Any(c => c.Id != model.Id &&
                (string.Equals(c.Name, model.Name, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(c.NameEn, model.NameEn, StringComparison.OrdinalIgnoreCase)));
        }
        private void SaveError(Exception ex)
        {
            logger.LogError(ex, "Could not save document type.");
            var duplicate = ex is DbUpdateException && ex.InnerException is SqlException sql
                && (sql.Number == 2601 || sql.Number == 2627);
            ModelState.AddModelError(string.Empty, duplicate
                ? ValidationMessages.DuplicateDocumentType : Messages.SaveFailed);
        }
    }
}
