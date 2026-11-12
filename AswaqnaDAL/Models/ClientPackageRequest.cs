using System;
using System.ComponentModel.DataAnnotations;
namespace AswaqnaDAL.Models
{
    public class ClientPackageRequest
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int RequestedByUserId { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string PlanNameEn { get; set; }
        public int BillingPeriodMonths { get; set; }
        public decimal PriceBeforeTax { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; }
        public string OperationKey { get; set; }
        public int Status { get; set; } // 0 pending, 1 approved, 2 rejected
        public DateTime CreatedOn { get; set; }
        public DateTime? ReviewedOn { get; set; }
        public int? ReviewedByUserId { get; set; }
        public string ReviewNote { get; set; }
        public int? ClientSubscriptionId { get; set; }
        [Timestamp] public byte[] RowVersion { get; set; }
        public virtual Clients Client { get; set; }
        public virtual FetureSubscription Plan { get; set; }
        public virtual AppUsers RequestedByUser { get; set; }
        public virtual AppUsers ReviewedByUser { get; set; }
        public virtual CLientFeatureSubscription ClientSubscription { get; set; }
    }
}
