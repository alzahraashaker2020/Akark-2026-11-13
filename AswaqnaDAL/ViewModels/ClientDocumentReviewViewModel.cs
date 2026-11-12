using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;

namespace AswaqnaDAL.ViewModels
{
    public class ClientDocumentReviewViewModel
    {
        public int Id { get; set; }
        public string RowVersion { get; set; }
        public int Decision { get; set; }
        [StringLength(1000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.DocumentNoteLength))]
        [Display(Name = nameof(Labels.ReviewNote), ResourceType = typeof(Labels))]
        public string ReviewNote { get; set; }
        public ClientDocument Document { get; set; }
        public bool CanApprove { get; set; }
        public bool IsLatest { get; set; }
    }
}
