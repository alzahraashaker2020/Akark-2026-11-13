using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class PackageCardsViewModel
    {
        public IEnumerable<FetureSubscription> Plans { get; set; } = new List<FetureSubscription>();
        public bool CanEdit { get; set; }
        public bool CanChoose { get; set; }
        public int SelectedPlanId { get; set; }
        public int BillingPeriodMonths { get; set; } = 1;
        public string PlanSelectId { get; set; }
        public string CycleSelectId { get; set; }
    }
}
