using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class UserEditProfileViewModel
    {
        public int Id {get;set;}
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [StringLength(50,MinimumLength=3,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalNameLength))]
        [Display(Name=nameof(Labels.PortalUserName),ResourceType=typeof(Labels))] public string UserName {get;set;}
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [EmailAddress(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalEmailInvalid))]
        [StringLength(100,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.AccountTextLength))] [Display(Name=nameof(Labels.PortalEmail),ResourceType=typeof(Labels))] public string Email {get;set;}
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [RegularExpression(@"^\+?[0-9][0-9 ()-]{5,23}$",ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestPhoneInvalid))]
        [Display(Name=nameof(Labels.PortalPhone),ResourceType=typeof(Labels))] public string Phone {get;set;}
        [StringLength(100,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.AccountTextLength))] [Display(Name=nameof(Labels.PortalAddress),ResourceType=typeof(Labels))] public string Address {get;set;}
        [Display(Name=nameof(Labels.SecurityProfileImage),ResourceType=typeof(Labels))] public IFormFile Image {get;set;}
        public string ExistingImagePath {get;set;}
    }
}
