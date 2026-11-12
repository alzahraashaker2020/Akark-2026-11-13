using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class ChangepasswordViewModel
    {
        public int userId {get;set;}
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [DataType(DataType.Password),Display(Name=nameof(Labels.SecurityOldPassword),ResourceType=typeof(Labels))]
        public string OldPassword {get;set;}
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [StringLength(100,MinimumLength=8,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordLength))]
        [DataType(DataType.Password),Display(Name=nameof(Labels.SecurityNewPassword),ResourceType=typeof(Labels))]
        public string NewPassword {get;set;}
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalRequired))]
        [Compare(nameof(NewPassword),ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.PortalPasswordMismatch))]
        [DataType(DataType.Password),Display(Name=nameof(Labels.SecurityConfirmPassword),ResourceType=typeof(Labels))]
        public string ConfirmNewPassword {get;set;}
    }
}
