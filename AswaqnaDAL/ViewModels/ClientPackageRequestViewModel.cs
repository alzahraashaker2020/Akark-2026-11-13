using System;
using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class ClientPackageRequestViewModel
    {
        public int PlanId { get; set; }
        public int BillingPeriodMonths { get; set; }=1;
        public decimal QuotedPrice { get; set; }
        public decimal QuotedTax { get; set; }
        public string QuotedCurrency { get; set; }
        public string OperationKey { get; set; }=Guid.NewGuid().ToString("N");
        public List<FetureSubscription> Plans { get; set; }=new List<FetureSubscription>();
        public ClientPackageRequest Pending { get; set; }
    }
}
