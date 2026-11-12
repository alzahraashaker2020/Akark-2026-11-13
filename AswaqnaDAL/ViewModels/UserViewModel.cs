using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class UserViewModel
    {
        public int id { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [StringLength(50,MinimumLength=3,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalNameLength))]
        [Display(Name=nameof(Labels.PortalUserName),ResourceType=typeof(Labels))] public string UserName { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [EmailAddress(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalEmailInvalid))]
        [StringLength(254,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestEmailLength))]
        [Display(Name=nameof(Labels.PortalEmail),ResourceType=typeof(Labels))] public string Email { get; set; }
        [Display(Name=nameof(Labels.PortalAddress),ResourceType=typeof(Labels))] public string Address { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [RegularExpression(@"^\+?[0-9][0-9 ()-]{5,23}$",ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestPhoneInvalid))]
        [Display(Name=nameof(Labels.PortalPhone),ResourceType=typeof(Labels))] public string Phone { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [StringLength(100,MinimumLength=8,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordLength))]
        [DataType(DataType.Password)] [Display(Name=nameof(Labels.PortalPassword),ResourceType=typeof(Labels))] public string Password { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [Compare("Password",ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordMismatch))]
        [DataType(DataType.Password)] [Display(Name=nameof(Labels.PortalConfirmPassword),ResourceType=typeof(Labels))] public string ConfirmPassword { get; set; }
        public bool state { get; set; }
        public int RoleID { get; set; }
    }
}
