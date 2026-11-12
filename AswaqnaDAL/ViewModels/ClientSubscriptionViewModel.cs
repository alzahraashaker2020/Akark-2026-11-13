using System;
using System.ComponentModel.DataAnnotations;
using AswaqnaDAL.Resources;
namespace AswaqnaDAL.ViewModels
{
    public class ClientSubscriptionViewModel
    {
        public int ClientId { get; set; }
        [Display(Name = nameof(Labels.PackageName), ResourceType = typeof(Labels))]
        public int FeatureSUbscriptionID { get; set; }
        [Display(Name = nameof(Labels.BillingPeriodMonths), ResourceType = typeof(Labels))]
        public int BillingPeriodMonths { get; set; } = 1;
        public string OperationKey { get; set; } = Guid.NewGuid().ToString("N");
    }
}
