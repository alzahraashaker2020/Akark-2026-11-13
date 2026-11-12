using System;

namespace AswaqnaDAL.Models
{
    public class OrderPromotion
    {
        public int Id { get; set; }
        public int? OrderId { get; set; }
        public int? OriginalOrderId { get; set; }
        public int ClientId { get; set; }
        public int ClientSubscriptionId { get; set; }
        public int PromotionProductId { get; set; }
        public int CreditLedgerId { get; set; }
        public string OrderTitle { get; set; }
        public string ProductName { get; set; }
        public string ProductNameEn { get; set; }
        public int CreditCost { get; set; }
        public int DurationDays { get; set; }
        public DateTime StartsOn { get; set; }
        public DateTime EndsOn { get; set; }
        public DateTime AccessEndsOn { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime? StoppedOn { get; set; }
        public int? StoppedByUserId { get; set; }
        public string OperationKey { get; set; }
        public virtual Orders Order { get; set; }
        public virtual Clients Client { get; set; }
        public virtual PromotionProduct PromotionProduct { get; set; }
        public virtual CLientFeatureSubscription ClientSubscription { get; set; }
        public virtual PromotionCreditLedger CreditLedger { get; set; }
    }
}
