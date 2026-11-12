using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.Help
{
    public class MerchantRegistrationDocuments
    {
        private readonly AswaknaContext db;private readonly ClientDocumentStorage storage;
        public MerchantRegistrationDocuments(AswaknaContext db,ClientDocumentStorage storage){this.db=db;this.storage=storage;}
        public async Task<List<ClientDocument>> Prepare(int clientTypeId,List<ClientDocumentUploadViewModel> submissions,CancellationToken cancellation)
        {
            submissions=submissions??new List<ClientDocumentUploadViewModel>();
            var rules=db.ClientTypeDocuments.Include(r=>r.DocumentType).Where(r=>r.ClientTypeId==clientTypeId && r.State && r.DocumentType.State).ToDictionary(r=>r.Id);
            if(submissions.Any(s=>s==null || !rules.ContainsKey(s.ClientTypeDocumentId)) || submissions.GroupBy(s=>s.ClientTypeDocumentId).Any(g=>g.Count()>1))throw new ValidationException(ValidationMessages.DocumentRuleChanged);
            if(submissions.Sum(s=>s.Files?.Sum(f=>f.Length)??0)>100L*1024*1024)throw new ValidationException(ValidationMessages.DocumentTotalSize);
            var documents=new List<ClientDocument>();var staged=new List<ClientDocumentFile>();
            try
            {
                foreach(var submission in submissions.Where(s=>s.Files?.Any()==true))
                {
                    var rule=rules[submission.ClientTypeDocumentId];
                    if(rule.RequireExpiryDate && !submission.ExpiryDate.HasValue)throw new ValidationException(ValidationMessages.DocumentExpiryRequired);
                    if(submission.ExpiryDate?.Date<DateTime.UtcNow.Date)throw new ValidationException(ValidationMessages.DocumentExpiryInvalid);
                    var files=await storage.Save(submission.Files,rule,cancellation);staged.AddRange(files);
                    documents.Add(new ClientDocument{ClientTypeDocumentId=rule.Id,Version=1,Status=0,SubmittedOn=DateTime.UtcNow,ExpiryDate=submission.ExpiryDate?.Date,MinFiles=rule.MinFiles,MaxFiles=rule.MaxFiles,MaxFileSizeMB=rule.MaxFileSizeMB,AllowImages=rule.AllowImages,AllowPdf=rule.AllowPdf,RequireExpiryDate=rule.RequireExpiryDate,Files=files});
                }
                return documents;
            }
            catch{storage.Delete(staged);throw;}
        }
    }
}
