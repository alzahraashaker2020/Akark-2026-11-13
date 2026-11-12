using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class ClientUserViewModel
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string RowVersion { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamValueRequired))]
        [RegularExpression(@"^[\p{L}\p{N}_.-]{3,50}$", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamNameInvalid))]
        [Display(Name = nameof(Labels.TeamUserName), ResourceType = typeof(Labels))]
        public string UserName { get; set; }
        [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.NameMaxLength))]
        [Display(Name = nameof(Labels.TeamRealName), ResourceType = typeof(Labels))]
        public string RealName { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamValueRequired))]
        [EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamEmailInvalid))]
        [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamEmailInvalid))]
        [Display(Name = nameof(Labels.TeamEmail), ResourceType = typeof(Labels))]
        public string Email { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamValueRequired))]
        [StringLength(50, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamPhoneInvalid))]
        [Display(Name = nameof(Labels.TeamPhone), ResourceType = typeof(Labels))]
        public string Phone { get; set; }
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamRoleInvalid))]
        [Display(Name = nameof(Labels.ClientUserRole), ResourceType = typeof(Labels))]
        public int ClientUserRoleId { get; set; }
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamPasswordLength))]
        [Display(Name = nameof(Labels.NewTeamPassword), ResourceType = typeof(Labels))]
        public string NewPassword { get; set; }
        [Compare(nameof(NewPassword), ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.TeamPasswordMismatch))]
        [DataType(DataType.Password)]
        [Display(Name = nameof(Labels.TeamConfirmPassword), ResourceType = typeof(Labels))]
        public string ConfirmPassword { get; set; }
        [Display(Name = nameof(Labels.State), ResourceType = typeof(Labels))]
        public bool State { get; set; } = true;
    }
}
