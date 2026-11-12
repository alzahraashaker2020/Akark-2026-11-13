using System;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;

namespace AswaqnaDAL.ViewModels
{
    public class ClientEditViewModel
    {
        public int Id { get; set; }
        public int? ClientTypeId { get; set; }
        public int? SubscrTypeByMonths { get; set; }
        public DateTime? SubscrDate { get; set; }
        public DateTime? RenewDate { get; set; }
        public ClientUserEditViewModel User { get; set; }
    }

    public class ClientUserEditViewModel
    {
        public string RealName { get; set; }
        public string Address { get; set; }
        [EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.EmailInvalid))]
        public string Email { get; set; }
        public bool? State { get; set; }
    }
}
