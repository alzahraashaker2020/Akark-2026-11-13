using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [Authorize(Roles = "Admin")]
    public class ClientDocumentReviewController : Controller
    {
        private readonly IClientDocumentRepository documents;
        private readonly ClientDocumentStorage storage;
        private readonly ILogger<ClientDocumentReviewController> logger;
        public ClientDocumentReviewController(IClientDocumentRepository documents, ClientDocumentStorage storage, ILogger<ClientDocumentReviewController> logger)
        { this.documents = documents; this.storage = storage; this.logger = logger; }
        public IActionResult Index(int page = 1) { return View(documents.List(page)); }
        public IActionResult Details(int id)
        {
            var document = documents.Find(id); if(document == null) return NotFound();
            return View(new ClientDocumentReviewViewModel { Id = id, Document = document, RowVersion = Convert.ToBase64String(document.RowVersion), IsLatest = documents.IsLatest(document), CanApprove = documents.CanApprove(document) });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Details([FromRoute] int id, [Bind("Id,RowVersion,Decision,ReviewNote")] ClientDocumentReviewViewModel model)
        {
            if(id != model.Id) return BadRequest();
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid), out var reviewer)) return Forbid();
            var document = documents.Find(id); if(document == null) return NotFound();
            model.Document = document; model.IsLatest = documents.IsLatest(document); model.CanApprove = documents.CanApprove(document);
            byte[] version = null;
            try { version = Convert.FromBase64String(model.RowVersion ?? ""); if(version.Length != 8) throw new FormatException(); }
            catch(FormatException) { ModelState.AddModelError(string.Empty, ValidationMessages.DocumentAlreadyReviewed); }
            if(model.Decision != 1 && model.Decision != 2) ModelState.AddModelError(nameof(model.Decision), ValidationMessages.InvalidReviewDecision);
            if(model.Decision == 2 && string.IsNullOrWhiteSpace(model.ReviewNote)) ModelState.AddModelError(nameof(model.ReviewNote), ValidationMessages.DocumentRejectionRequired);
            if(!ModelState.IsValid) return View(model);
            try { documents.Review(id, reviewer, version, model.Decision, model.ReviewNote); TempData["DocumentMessage"] = Messages.DocumentReviewed; return RedirectToAction(nameof(Details), new { id }); }
            catch(ValidationException ex) { ModelState.AddModelError(string.Empty, ex.Message); return View(model); }
            catch(DbUpdateConcurrencyException) { ModelState.AddModelError(string.Empty, ValidationMessages.DocumentAlreadyReviewed); return View(model); }
            catch(Exception ex) { logger.LogError(ex, "Document review failed."); ModelState.AddModelError(string.Empty, Messages.SaveFailed); return View(model); }
        }
        [HttpGet,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
        public IActionResult Preview(int id)
        {
            var file=documents.FindFile(id);if(file==null || (file.ContentType!="image/png" && file.ContentType!="image/jpeg"))return NotFound();
            var path=storage.PathFor(file.StorageName);if(!System.IO.File.Exists(path))return NotFound();
            Response.Headers["X-Content-Type-Options"]="nosniff";Response.Headers["Content-Security-Policy"]="default-src 'none'; sandbox";
            return PhysicalFile(path,file.ContentType);
        }
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Download(int id)
        {
            var file = documents.FindFile(id); if(file == null) return NotFound();
            var path = storage.PathFor(file.StorageName); if(!System.IO.File.Exists(path)) return NotFound();
            Response.Headers["X-Content-Type-Options"] = "nosniff"; Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox";
            return PhysicalFile(path, file.ContentType, file.OriginalName);
        }
    }
}
