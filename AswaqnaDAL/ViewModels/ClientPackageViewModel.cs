using System;
using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class ClientPackageViewModel
    {
        public int ClientId { get; set; }
        public string MerchantName { get; set; }
        public bool IsLegacy { get; set; }
        public bool InGrace { get; set; }
        public bool IsFallback { get; set; }
        public bool CanPublish { get; set; }
        public int ActiveListingLimit { get; set; }
        public int ListingDurationDays { get; set; }
        public int MaxImages { get; set; }
        public int TeamMembersLimit { get; set; }
        public int ActiveListingsUsed { get; set; }
        public int ActiveSeatsUsed { get; set; }
        public long PromotionBalance { get; set; }
        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public CLientFeatureSubscription Subscription { get; set; }
        public List<CLientFeatureSubscription> History { get; set; } = new List<CLientFeatureSubscription>();
        public List<PromotionCreditLedger> CreditHistory { get; set; } = new List<PromotionCreditLedger>();
    }
}
