using System.Collections.Generic;
using System.Linq;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.Controllers
{
    public partial class LoginController
    {
        private List<ClientDocumentUploadViewModel> RegistrationDocumentModels(int? clientTypeId,List<ClientDocumentUploadViewModel> drafts=null)
        {
            if(!clientTypeId.HasValue || !db.ClientTypes.Any(t=>t.Id==clientTypeId && t.State))return new List<ClientDocumentUploadViewModel>();
            return db.ClientTypeDocuments.AsNoTracking().Include(r=>r.DocumentType).Where(r=>r.ClientTypeId==clientTypeId && r.State && r.DocumentType.State).OrderBy(r=>r.Id).ToList().Select(r=>new ClientDocumentUploadViewModel{ClientTypeDocumentId=r.Id,Requirement=r,ExpiryDate=drafts?.FirstOrDefault(d=>d?.ClientTypeDocumentId==r.Id)?.ExpiryDate}).ToList();
        }
        [HttpGet,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
        public IActionResult RegistrationDocuments(int id)
        {if(!db.ClientTypes.Any(t=>t.Id==id && t.State))return NotFound();return PartialView("~/Views/Shared/_RegistrationDocuments.cshtml",RegistrationDocumentModels(id));}
    }
}
