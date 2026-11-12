using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class GuestInterestViewModel : UserRequestCreateViewModel
    {
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestNameRequired))]
        [StringLength(100,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestNameLength))]
        [Display(Name=nameof(Labels.GuestName),ResourceType=typeof(Labels))]
        public string ContactName { get; set; }
        [Required(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestPhoneRequired))]
        [RegularExpression(@"^\+?[0-9][0-9 ()-]{5,23}$",ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestPhoneInvalid))]
        [Display(Name=nameof(Labels.GuestPhone),ResourceType=typeof(Labels))]
        public string ContactPhone { get; set; }
        [EmailAddress(ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestEmailInvalid))]
        [StringLength(254,ErrorMessageResourceType=typeof(ValidationMessages),ErrorMessageResourceName=nameof(ValidationMessages.GuestEmailLength))]
        [Display(Name=nameof(Labels.GuestEmail),ResourceType=typeof(Labels))]
        public string ContactEmail { get; set; }
        public bool ContactConsent { get; set; }
        public string FormProof { get; set; }
        public string Website { get; set; }
    }
}
