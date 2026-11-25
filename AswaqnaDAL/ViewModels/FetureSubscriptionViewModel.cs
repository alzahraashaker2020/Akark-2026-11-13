using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class FetureSubscriptionViewModel
    {
        public int Id { get; set; }
        public double Value { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRequired))]
        [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name = nameof(Labels.NameAr), ResourceType = typeof(Labels))]
        public string Name { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRequired))]
        [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name = nameof(Labels.NameEn), ResourceType = typeof(Labels))]
        public string NameEn { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRequired))]
        [StringLength(2000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name = nameof(Labels.PackageDescription), ResourceType = typeof(Labels))]
        public string Description { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRequired))]
        [StringLength(2000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageMaxLength))]
        [Display(Name = nameof(Labels.PackageDescriptionEn), ResourceType = typeof(Labels))]
        public string DescriptionEn { get; set; }
        [Display(Name = nameof(Labels.PackageClassification), ResourceType = typeof(Labels))]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public int Id_Subscriptiontype { get; set; }
        public string Name_Subscriptiontype { get; set; }
        public bool IsConfigured { get; set; }
        [Display(Name = nameof(Labels.ActiveListingLimit), ResourceType = typeof(Labels))]
        [Range(0, 100000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public int ActiveListingLimit { get; set; } = 2;
        [Display(Name = nameof(Labels.ListingDurationDays), ResourceType = typeof(Labels))]
        [Range(1, 3650, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public int ListingDurationDays { get; set; } = 30;
        [Display(Name = nameof(Labels.MaxImages), ResourceType = typeof(Labels))]
        [Range(1, 40, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public int MaxImages { get; set; } = 8;
        [Display(Name = nameof(Labels.TeamMembersLimit), ResourceType = typeof(Labels))]
        [Range(1, 1000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public int TeamMembersLimit { get; set; } = 1;
        [Display(Name = nameof(Labels.MonthlyPromotionCredits), ResourceType = typeof(Labels))]
        [Range(0, 1000000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public int ProjectLimit {get;set;}
        public int MonthlyHomepageCredits {get;set;}
        public int MonthlyPromotionCredits { get; set; } = 0;
        [Display(Name = nameof(Labels.MonthlyPrice), ResourceType = typeof(Labels))]
        [Range(typeof(decimal), "0", "1000000000", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public decimal MonthlyPrice { get; set; }
        [Display(Name = nameof(Labels.QuarterlyPrice), ResourceType = typeof(Labels))]
        [Range(typeof(decimal), "0", "1000000000", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public decimal QuarterlyPrice { get; set; }
        [Display(Name = nameof(Labels.AnnualPrice), ResourceType = typeof(Labels))]
        [Range(typeof(decimal), "0", "1000000000", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public decimal AnnualPrice { get; set; }
        [Display(Name = nameof(Labels.TaxRate), ResourceType = typeof(Labels))]
        [Range(typeof(decimal), "0", "100", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRange))]
        public decimal TaxRate { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageRequired))]
        [Display(Name = nameof(Labels.Currency), ResourceType = typeof(Labels))]
        [RegularExpression("^[A-Z]{3}$", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.PackageCurrencyInvalid))]
        public string Currency { get; set; }
        [Display(Name = nameof(Labels.State), ResourceType = typeof(Labels))]
        public bool State { get; set; } = true;
        [Display(Name = nameof(Labels.IsDefaultFree), ResourceType = typeof(Labels))]
        public bool IsDefaultFree { get; set; }
    }
}
