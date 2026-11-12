using System;
using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class OrderHistoryListViewModel
    {
        public List<OrderHistory> Listings { get; set; }
        public List<Clients> Clients { get; set; }
        public string Search { get; set; }
        public int? ClientId { get; set; }
        public bool DeletedOnly { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
    }
    public class OrderHistoryEnquiryViewModel
    {
        public int RequestId { get; set; }
        public string Name { get; set; }
        public int? InterestType { get; set; }
        public int State { get; set; }
        public bool IsInterest { get; set; }
        public DateTime SentOn { get; set; }
        public DateTime? FirstMessageOn { get; set; }
        public DateTime? LastMessageOn { get; set; }
        public int MessageCount { get; set; }
    }
    public class OrderHistoryDetailsViewModel
    {
        public OrderHistory Latest { get; set; }
        public List<OrderHistory> History { get; set; }
        public bool BeforeTracking { get; set; }
        public bool Visible { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public int InterestCount { get; set; }
        public List<OrderHistoryEnquiryViewModel> Interests { get; set; }
        public List<OrderPromotion> Promotions { get; set; }
    }
}
