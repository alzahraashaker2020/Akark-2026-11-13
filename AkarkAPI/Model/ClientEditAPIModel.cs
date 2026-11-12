using System;
using AswaqnaDAL.Resources;
using System.ComponentModel.DataAnnotations;

namespace AkarkAPI.Model
{
    public class ClientEditAPIModel
    {
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.ValueRequired))]
        public string UserName { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.ValueRequired))]
        public string Password { get; set; }
        [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.ValueRequired))]
        public int? IndustryId { get; set; }
        public int? ClientTypeId { get; set; }
        public DateTime? SubscrDate { get; set; }
        public int? SubscrTypeByMonths { get; set; }
        public DateTime? RenewDate { get; set; }
    }
}
