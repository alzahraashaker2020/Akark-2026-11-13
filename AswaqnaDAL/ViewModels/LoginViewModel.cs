using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalUserNameRequired))]
        [Display(Name=nameof(Labels.PortalUserName),ResourceType=typeof(Labels))]
        public string UserName { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordRequired))]
        [Display(Name=nameof(Labels.PortalPassword),ResourceType=typeof(Labels))]
        [DataType(DataType.Password)] public string Password { get; set; }
        [Display(Name=nameof(Labels.PortalRemember),ResourceType=typeof(Labels))]
        public bool RememberMe { get; set; }
    }
}
