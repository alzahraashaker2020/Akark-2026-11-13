using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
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
    [Authorize(Roles = "Client,ClientUser")]
    [ClientUserAccess]
    public class ClientDocumentController : Controller
    {
        private readonly AswaknaContext db;
        private readonly IClientUserRepository team;
        private readonly IRepository<ClientTypeDocument> requirements;
        private readonly IClientDocumentRepository documents;
        private readonly ClientDocumentStorage storage;
        private readonly ILogger<ClientDocumentController> logger;
        public ClientDocumentController(AswaknaContext db, IRepository<ClientTypeDocument> requirements, IClientDocumentRepository documents,
            ClientDocumentStorage storage, ILogger<ClientDocumentController> logger, IClientUserRepository team)
        { this.db = db; this.requirements = requirements; this.documents = documents; this.storage = storage; this.logger = logger; this.team = team; }
        private Clients CurrentClient()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid), out var userId)) return null;
            var actor = team.Resolve(userId);
            if(actor == null || !actor.CanManageDocuments) return null;
            return db.Clients.AsNoTracking().Include(c => c.ClientType).FirstOrDefault(c => c.Id == actor.Client.Id && !c.DeleteState);
        }
        public IActionResult Index(int page = 1)
        {
            var client = CurrentClient(); if(client == null) return NotFound();
            return View(new ClientDocumentRequirementsViewModel
            {
                HasClientType = client.ClientType != null,
                ClientTypeName = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? client.ClientType?.Name : client.ClientType?.NameEn,
                Requirements = client.ClientTypeId.HasValue ? requirements.FindList(client.ClientTypeId.Value).Where(r => r.State && r.DocumentType.State) : new System.Collections.Generic.List<ClientTypeDocument>(),
                Submissions = documents.List(page, client.Id)
            });
        }
        public IActionResult Upload(int id)
        {
            var client = CurrentClient(); var rule = documents.FindRule(id);
            if(client == null || rule == null || rule.ClientTypeId != client.ClientTypeId || !rule.State || !rule.DocumentType.State) return NotFound();
            return View(new ClientDocumentUploadViewModel { ClientTypeDocumentId = rule.Id, Requirement = rule });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(110100480)]
        [RequestFormLimits(MultipartBodyLengthLimit = 110100480)]
        public async Task<IActionResult> Upload([FromRoute] int id, [Bind("ClientTypeDocumentId,ExpiryDate,Files")] ClientDocumentUploadViewModel model)
        {
            if(id != model.ClientTypeDocumentId) return BadRequest();
            var client = CurrentClient(); var rule = documents.FindRule(id);
            if(client == null || rule == null || rule.ClientTypeId != client.ClientTypeId || !rule.State || !rule.DocumentType.State) return NotFound();
            model.Requirement = rule;
            if(ModelState.TryGetValue(nameof(model.ExpiryDate), out var dateState) && dateState.Errors.Count > 0)
            { ModelState.Remove(nameof(model.ExpiryDate)); ModelState.AddModelError(nameof(model.ExpiryDate), ValidationMessages.DocumentExpiryInvalid); }
            if(rule.RequireExpiryDate && !model.ExpiryDate.HasValue) ModelState.AddModelError(nameof(model.ExpiryDate), ValidationMessages.DocumentExpiryRequired);
            if(model.ExpiryDate?.Date < DateTime.UtcNow.Date) ModelState.AddModelError(nameof(model.ExpiryDate), ValidationMessages.DocumentExpiryInvalid);
            if(!ModelState.IsValid) return View(model);
            System.Collections.Generic.List<ClientDocumentFile> files = null;
            try
            {
                files = await storage.Save(model.Files, rule, HttpContext.RequestAborted);
                var document = new ClientDocument { ClientId = client.Id, ClientTypeDocumentId = rule.Id, ExpiryDate = model.ExpiryDate?.Date,
                    MinFiles = rule.MinFiles, MaxFiles = rule.MaxFiles, MaxFileSizeMB = rule.MaxFileSizeMB,
                    AllowImages = rule.AllowImages, AllowPdf = rule.AllowPdf, RequireExpiryDate = rule.RequireExpiryDate, Files = files };
                documents.Add(document, int.Parse(User.FindFirstValue(ClaimTypes.PrimarySid)));
                TempData["DocumentMessage"] = Messages.DocumentSubmitted; return RedirectToAction(nameof(Index));
            }
            catch(ValidationException ex) { if(files != null) storage.Delete(files); ModelState.AddModelError(string.Empty, ex.Message); return View(model); }
            catch(Exception ex) { if(files != null) storage.Delete(files); logger.LogError(ex, "Document upload failed."); ModelState.AddModelError(string.Empty, Messages.SaveFailed); return View(model); }
        }
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Download(int id)
        {
            var client = CurrentClient(); var file = documents.FindFile(id);
            if(client == null || file == null || file.ClientDocument.ClientId != client.Id) return NotFound();
            var path = storage.PathFor(file.StorageName); if(!System.IO.File.Exists(path)) return NotFound();
            Response.Headers["X-Content-Type-Options"] = "nosniff"; Response.Headers["Content-Security-Policy"] = "default-src 'none'; sandbox";
            return PhysicalFile(path, file.ContentType, file.OriginalName);
        }
    }
}
