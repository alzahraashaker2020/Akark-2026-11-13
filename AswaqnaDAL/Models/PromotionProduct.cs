using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;

namespace AswaqnaDAL.Models
{
    public class PromotionProduct
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [StringLength(100,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name=nameof(Labels.NameAr),ResourceType=typeof(Labels))]
        public string Name { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [StringLength(100,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name=nameof(Labels.NameEn),ResourceType=typeof(Labels))]
        public string NameEn { get; set; }
        [Range(1,1000000,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PackageRange))]
        [Display(Name=nameof(Labels.PromotionCost),ResourceType=typeof(Labels))]
        public int CreditCost { get; set; } = 1;
        [Range(1,90,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PackageRange))]
        [Display(Name=nameof(Labels.PromotionDuration),ResourceType=typeof(Labels))]
        public int DurationDays { get; set; } = 7;
        [Display(Name=nameof(Labels.State),ResourceType=typeof(Labels))]
        public bool State { get; set; } = true;
    }
}
