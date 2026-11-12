using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;

namespace AswaqnaDAL.Models
{
    public class ClientTypeDocument
    {
        public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.InvalidDocumentReferences))]
        [Display(Name = nameof(Labels.ClientTypeName), ResourceType = typeof(Labels))]
        public int ClientTypeId { get; set; }
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.InvalidDocumentReferences))]
        [Display(Name = nameof(Labels.DocumentTypeName), ResourceType = typeof(Labels))]
        public int DocumentTypeId { get; set; }
        [Display(Name = nameof(Labels.IsRequired), ResourceType = typeof(Labels))]
        public bool IsRequired { get; set; } = true;
        [Range(1, 50, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.FileCountRange))]
        [Display(Name = nameof(Labels.MinFiles), ResourceType = typeof(Labels))]
        public int MinFiles { get; set; } = 1;
        [Range(1, 50, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.FileCountRange))]
        [Display(Name = nameof(Labels.MaxFiles), ResourceType = typeof(Labels))]
        public int MaxFiles { get; set; } = 2;
        [Range(1, 25, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.FileSizeRange))]
        [Display(Name = nameof(Labels.MaxFileSizeMB), ResourceType = typeof(Labels))]
        public int MaxFileSizeMB { get; set; } = 5;
        [Display(Name = nameof(Labels.AllowImages), ResourceType = typeof(Labels))]
        public bool AllowImages { get; set; } = true;
        [Display(Name = nameof(Labels.AllowPdf), ResourceType = typeof(Labels))]
        public bool AllowPdf { get; set; } = true;
        [Display(Name = nameof(Labels.RequireExpiryDate), ResourceType = typeof(Labels))]
        public bool RequireExpiryDate { get; set; }
        [Display(Name = nameof(Labels.State), ResourceType = typeof(Labels))]
        public bool State { get; set; } = true;
        public virtual ClientType ClientType { get; set; }
        public virtual DocumentType DocumentType { get; set; }
    }
}
