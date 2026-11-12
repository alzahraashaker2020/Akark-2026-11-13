using System;
using System.Collections.Generic;
using AswaqnaDAL.Models;

namespace AswaqnaDAL.ViewModels
{
    public class OrderPromotionViewModel
    {
        public int OrderId { get; set; }
        public int PromotionProductId { get; set; }
        public int ExpectedCreditCost { get; set; }
        public int ExpectedDurationDays { get; set; }
        public string OperationKey { get; set; } = Guid.NewGuid().ToString("N");
    }
    public class OrderPromotionQuoteViewModel
    {
        public OrderPromotionViewModel Request { get; set; }
        public string OrderTitle { get; set; }
        public int ClientId { get; set; }
        public long Balance { get; set; }
        public DateTime StartsOn { get; set; }
        public DateTime EndsOn { get; set; }
        public bool CanPromote { get; set; }
        public string Error { get; set; }
        public PromotionProduct Product { get; set; }
        public OrderPromotion CurrentPromotion { get; set; }
        public List<PromotionProduct> Products { get; set; } = new List<PromotionProduct>();
    }
}
