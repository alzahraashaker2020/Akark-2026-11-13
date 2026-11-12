using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public class ClientDocument
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ClientTypeDocumentId { get; set; }
        public int SubmittedByUserId { get; set; }
        public DateTime SubmittedOn { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int Version { get; set; }
        public int Status { get; set; } // 0 pending, 1 approved, 2 rejected
        public int? ReviewedByUserId { get; set; }
        public DateTime? ReviewedOn { get; set; }
        public string ReviewNote { get; set; }
        public int MinFiles { get; set; }
        public int MaxFiles { get; set; }
        public int MaxFileSizeMB { get; set; }
        public bool AllowImages { get; set; }
        public bool AllowPdf { get; set; }
        public bool RequireExpiryDate { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
        public virtual Clients Client { get; set; }
        public virtual ClientTypeDocument ClientTypeDocument { get; set; }
        public virtual ICollection<ClientDocumentFile> Files { get; set; } = new List<ClientDocumentFile>();
    }
}
