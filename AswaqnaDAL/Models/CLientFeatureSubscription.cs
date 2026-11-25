using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class CLientFeatureSubscription
    {
        public int ID { get; set; }

        [ForeignKey("Client")]
        public int CLientID { get; set; }

        [ForeignKey("FetureSubscription")]
        public int FeatureSUbscriptionID { get; set; }

        public int TotalValue { get; set; }

        public string Valuetype { get; set; }



        public string OperationKey { get; set; }
        public bool IsManaged { get; set; }
        public bool IsActive { get; set; }
        public bool IsFreePlan { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int BillingPeriodMonths { get; set; }
        public string PlanName { get; set; }
        public string PlanNameEn { get; set; }
        public string Currency { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TotalAmount { get; set; }
        public int ActiveListingLimit { get; set; }
        public int ListingDurationDays { get; set; }
        public int MaxImages { get; set; }
        public int TeamMembersLimit { get; set; }
        public int ProjectLimit {get;set;}
        public int MonthlyHomepageCredits {get;set;}
        public int MonthlyPromotionCredits { get; set; }
        public int? CreatedByUserId { get; set; }

        public virtual Clients  Client { get; set; }
        public virtual FetureSubscription FetureSubscription { get; set; }


    }
}
