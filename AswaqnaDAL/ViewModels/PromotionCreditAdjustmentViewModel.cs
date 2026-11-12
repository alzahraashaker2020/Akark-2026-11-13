using System;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class PromotionCreditAdjustmentViewModel
    {
        public int ClientId { get; set; }
        public string OperationKey { get; set; } = Guid.NewGuid().ToString("N");
        [Display(Name = nameof(Labels.CreditDelta), ResourceType = typeof(Labels))]
        public int Delta { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRequired))]
        [StringLength(1000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name = nameof(Labels.CreditNote), ResourceType = typeof(Labels))]
        public string Note { get; set; }
    }
}
