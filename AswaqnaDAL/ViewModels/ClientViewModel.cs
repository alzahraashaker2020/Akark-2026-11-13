using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

using AswaqnaDAL.Resources;

namespace AswaqnaDAL.ViewModels
{
    public class ClientViewModel
    {
        public List<ClientDocumentUploadViewModel> Documents { get; set; } = new List<ClientDocumentUploadViewModel>();


        [Display(Name=nameof(Labels.AdvertiserImage),ResourceType=typeof(Labels))]
        public Microsoft.AspNetCore.Http.IFormFile Image { get; set; }

        public int id { set; get; }

        [Required(ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.ClientTypeRequired))]
        [Display(Name = nameof(Labels.ClientTypeName), ResourceType = typeof(Labels))]
        public int? ClientTypeId { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.TeamUserName),ResourceType=typeof(Labels))]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.TeamEmail),ResourceType=typeof(Labels))]
        [RegularExpression(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}", ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationEmailInvalid))]
        public string Email { get; set; }

        [Display(Name=nameof(Labels.MerchantAddress),ResourceType=typeof(Labels))]
        public string Address { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.TeamPhone),ResourceType=typeof(Labels))]
        [RegularExpression(@"^[0][1-9]\d{9}$|^[1-9]\d{9}$", ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationPhoneInvalid))]
        public string Phone { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.MerchantIndustry),ResourceType=typeof(Labels))]
        public int? IndustryId { get; set; }

        
        [Display(Name=nameof(Labels.StartDate),ResourceType=typeof(Labels))]
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime? SubscrDate { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.BillingPeriodMonths),ResourceType=typeof(Labels))]
        public int? SubscrTypeByMonths { get; set; } = 1;

        [Display(Name=nameof(Labels.EndDate),ResourceType=typeof(Labels))]
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime? RenewDate { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.PackageName),ResourceType=typeof(Labels))]
        public int Id_FetureSubscription { get; set; }

        [Display(Name=nameof(Labels.PackageName),ResourceType=typeof(Labels))]
        public int? Id_Subscription { get; set; }
        public int? Id_SubscriptionType { get; set; }
        public string Name_FetureSubscription { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.TeamPassword),ResourceType=typeof(Labels))]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationRequired))]
        [Display(Name=nameof(Labels.TeamConfirmPassword),ResourceType=typeof(Labels))]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.RegistrationPasswordMismatch))]
        public string ConfirmPassword { get; set; }

        public double? value { get; set; }
        public double? Total { get; set; }
        public string Description { get; set; }
    }
}
