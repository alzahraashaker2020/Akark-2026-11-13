using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class ClientDocumentRepository : IClientDocumentRepository
    {
        private readonly AswaknaContext db;
        public ClientDocumentRepository(AswaknaContext db) { this.db = db; }
        public ClientTypeDocument FindRule(int id)
        { return db.ClientTypeDocuments.AsNoTracking().Include(r => r.DocumentType).Include(r => r.ClientType).FirstOrDefault(r => r.Id == id); }
        public ClientDocument Find(int id)
        { return Query().FirstOrDefault(d => d.Id == id); }
        private IQueryable<ClientDocument> Query()
        { return db.ClientDocuments.AsNoTracking().Include(d => d.Client).ThenInclude(c => c.User)
            .Include(d => d.ClientTypeDocument).ThenInclude(r => r.DocumentType).Include(d => d.Files); }
        public ClientDocumentFile FindFile(int id)
        { return db.ClientDocumentFiles.AsNoTracking().Include(f => f.ClientDocument).ThenInclude(d => d.Client).FirstOrDefault(f => f.Id == id); }
        public ClientDocumentListViewModel List(int page, int? clientId = null)
        {
            page = Math.Max(1, Math.Min(page, 100000));
            var query = Query(); if (clientId.HasValue) query = query.Where(d => d.ClientId == clientId);
            var rows = query.OrderByDescending(d => d.Id).Skip((page - 1) * 25).Take(26).ToList();
            var next = rows.Count > 25; if (next) rows.RemoveAt(25);
            var ids = rows.Select(d => d.Id).ToList();
            var latest = db.ClientDocuments.Where(d => ids.Contains(d.Id) && !db.ClientDocuments.Any(l => l.ClientId == d.ClientId && l.ClientTypeDocumentId == d.ClientTypeDocumentId && l.Version > d.Version)).Select(d => d.Id).ToList();
            return new ClientDocumentListViewModel { Documents = rows, Page = page, HasNext = next, LatestIds = latest };
        }
        public bool IsLatest(ClientDocument document)
        { return !db.ClientDocuments.Any(d => d.ClientId == document.ClientId && d.ClientTypeDocumentId == document.ClientTypeDocumentId && d.Version > document.Version); }
        private static bool Matches(ClientDocument d, ClientTypeDocument r)
        { return r != null && r.State && r.DocumentType.State && d.MinFiles == r.MinFiles && d.MaxFiles == r.MaxFiles
            && d.MaxFileSizeMB == r.MaxFileSizeMB && d.AllowImages == r.AllowImages && d.AllowPdf == r.AllowPdf && d.RequireExpiryDate == r.RequireExpiryDate; }
        public bool CanApprove(ClientDocument document)
        {
            var rule = FindRule(document.ClientTypeDocumentId);
            return document.Status == 0 && IsLatest(document) && !document.Client.DeleteState
                && document.Client.ClientTypeId == rule?.ClientTypeId && Matches(document, rule)
                && (!rule.RequireExpiryDate || document.ExpiryDate.HasValue)
                && (!document.ExpiryDate.HasValue || document.ExpiryDate.Value.Date >= DateTime.UtcNow.Date);
        }
        public void Add(ClientDocument document, int userId)
        {
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var actor = new ClientUserRepository(db).Resolve(userId);
            var client = actor != null && actor.CanManageDocuments && actor.Client.Id == document.ClientId ? actor.Client : null;
            var rule = FindRule(document.ClientTypeDocumentId);
            if (client == null || client.ClientTypeId != rule?.ClientTypeId || !Matches(document, rule))
                throw new ValidationException(ValidationMessages.DocumentRuleChanged);
            if (document.Files.Count < rule.MinFiles || document.Files.Count > rule.MaxFiles)
                throw new ValidationException(string.Format(ValidationMessages.DocumentFileCount, rule.MinFiles, rule.MaxFiles));
            if ((rule.RequireExpiryDate && !document.ExpiryDate.HasValue) || document.ExpiryDate?.Date < DateTime.UtcNow.Date)
                throw new ValidationException(ValidationMessages.DocumentExpiryInvalid);
            document.Version = (db.ClientDocuments.Where(d => d.ClientId == document.ClientId && d.ClientTypeDocumentId == document.ClientTypeDocumentId)
                .Select(d => (int?)d.Version).Max() ?? 0) + 1;
            document.SubmittedByUserId = userId; document.SubmittedOn = DateTime.UtcNow;
            document.Status = 0; document.ReviewedByUserId = null; document.ReviewedOn = null; document.ReviewNote = null;
            db.ClientDocuments.Add(document); db.SaveChanges(); transaction.Commit();
        }
        public void Review(int id, int reviewerId, byte[] rowVersion, int decision, string note)
        {
            if (decision != 1 && decision != 2) throw new ValidationException(ValidationMessages.InvalidReviewDecision);
            if (decision == 2 && string.IsNullOrWhiteSpace(note)) throw new ValidationException(ValidationMessages.DocumentRejectionRequired);
            if (note?.Length > 1000) throw new ValidationException(ValidationMessages.DocumentNoteLength);
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var current = Find(id);
            if (current == null || current.Status != 0 || !IsLatest(current)) throw new ValidationException(ValidationMessages.DocumentAlreadyReviewed);
            if (decision == 1 && !CanApprove(current)) throw new ValidationException(ValidationMessages.DocumentRuleChanged);
            var record = db.ClientDocuments.Find(id);
            db.Entry(record).Property(d => d.RowVersion).OriginalValue = rowVersion;
            record.Status = decision; record.ReviewNote = note?.Trim(); record.ReviewedByUserId = reviewerId; record.ReviewedOn = DateTime.UtcNow;
            db.SaveChanges(); transaction.Commit();
        }
    }
}
