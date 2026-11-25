using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;

namespace AswaqnaDAL.Models
{
    public class ClientType
    {
        [Display(Name = nameof(Labels.Id), ResourceType = typeof(Labels))]
        public int Id { get; set; }

        [Required(ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.ClientTypeNameRequired))]
        [Display(Name = nameof(Labels.NameAr), ResourceType = typeof(Labels))]
        [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.NameMaxLength))]
        public string Name { get; set; }

        [Required(ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.NameEnRequired))]
        [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.NameMaxLength))]
        [Display(Name = nameof(Labels.NameEn), ResourceType = typeof(Labels))]
        public string NameEn { get; set; }

        [Display(Name = nameof(Labels.State), ResourceType = typeof(Labels))]
        public bool State { get; set; } = true;
        [Display(Name = nameof(Labels.AllowFreePlan), ResourceType = typeof(Labels))]
        public bool AllowFreePlan { get; set; } = true;
    }
}