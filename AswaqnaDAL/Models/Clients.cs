using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using AswaqnaDAL.Resources;

namespace AswaqnaDAL.Models
{
    public partial class Clients
    {
        public Clients()
        {
            FeaturesClients = new HashSet<FeaturesClients>();
            Offers = new HashSet<Offers>();
            ProductData = new HashSet<ProductData>();
            RequestDetails = new HashSet<RequestDetails>();
            Maintenances = new HashSet<Maintenance>();
            Ratings = new HashSet<Rating>();
        }

        [DisplayName("#")]
        public int Id { get; set; }
        public int? AccountManagerUserId {get;set;}

        [Required(ErrorMessage = " يجب اختيار مجال العمل ")]
        public int? IndustryId { get; set; }

        [DisplayName(" حالة التاجر")]
        public bool DeleteState { get; set; }
        public int? UserId { get; set; }

        [Display(Name = nameof(Labels.ClientTypeName), ResourceType = typeof(Labels))]
        public int? ClientTypeId { get; set; }
        public virtual ClientType ClientType { get; set; }

        [DisplayName("تاريخ الاشتراك")]
        [DisplayFormat(DataFormatString = "{0:yyyy'/'MM'/'dd}", ApplyFormatInEditMode = true)]
        public DateTime? SubscrDate { get; set; }
        public int? SubscrTypeByMonths { get; set; }

        [DisplayName("تاريخ التجديد")]
        [DisplayFormat(DataFormatString = "{0:yyyy'/'MM'/'dd}", ApplyFormatInEditMode = true)]
        public DateTime? RenewDate { get; set; }


        public virtual Industries Industry { get; set; }
        public virtual AppUsers User { get; set; }
        public virtual ICollection<FeaturesClients> FeaturesClients { get; set; }
        public virtual ICollection<Offers> Offers { get; set; }
        public virtual ICollection<ProductData> ProductData { get; set; }
        public virtual ICollection<RequestDetails> RequestDetails { get; set; }
        public virtual ICollection<Maintenance> Maintenances { set; get; }
        public virtual ICollection<Rating> Ratings { set; get; }
        public virtual ICollection<UserRequest> UserRequests { get; set; }

        public virtual ICollection<CLientFeatureSubscription> CLientFeatureSubscriptions{ get; set; }

        

    }
}
