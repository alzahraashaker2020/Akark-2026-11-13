using System;
namespace AswaqnaDAL.Models
{
    public class PromotionCreditLedger
    {
        public int Id { get; set; }
        public int ClientSubscriptionId { get; set; }
        public int ClientId { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime ExpiresOn { get; set; }
        public int Delta { get; set; }
        public string ReasonCode { get; set; }
        public string Note { get; set; }
        public string OperationKey { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedOn { get; set; }
        public virtual CLientFeatureSubscription ClientSubscription { get; set; }
    }
}
