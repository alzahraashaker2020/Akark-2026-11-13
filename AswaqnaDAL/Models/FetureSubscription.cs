using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class FetureSubscription
    {
        [DisplayName("#")]
        public int Id { get; set; }


        [Required(ErrorMessage = " يجب ادخال اسم الاشتراك ")]
        [DisplayName("الاشتراك")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = " يجب ادخال حالة الاشتراك ")]
        [DisplayName("حالة الاشتراك")]
        [ForeignKey("Subscriptiontype")]
        public int Id_Subscriptiontype { get; set; }


        [Required(ErrorMessage = " يجب ادخال قيمة الاشتراك ")]
        [DisplayName("قيمة الاشتراك")]
        public double Value { get; set; }

        [Required(ErrorMessage = " يجب ادخال وصف الاشتراك ")]
        [DisplayName("وصف الاشتراك")]
        public string Description { get; set; }

        public string NameEn { get; set; }
        public string DescriptionEn { get; set; }
        public bool IsConfigured { get; set; }
        public bool State { get; set; } = true;
        public bool IsDefaultFree { get; set; }
        public int ActiveListingLimit { get; set; }
        public int ListingDurationDays { get; set; } = 30;
        public int MaxImages { get; set; } = 8;
        public int TeamMembersLimit { get; set; } = 1;
        public int ProjectLimit {get;set;}
        public int MonthlyHomepageCredits {get;set;}
        public int MonthlyPromotionCredits { get; set; }
        public decimal MonthlyPrice { get; set; }
        public decimal QuarterlyPrice { get; set; }
        public decimal AnnualPrice { get; set; }
        public decimal TaxRate { get; set; }
        public string Currency { get; set; }

        public virtual Subscriptiontype Subscriptiontype { set; get; }
        public virtual ICollection<CLientFeatureSubscription> CLientFeatureSubscriptions { get; set; }

    }
}
