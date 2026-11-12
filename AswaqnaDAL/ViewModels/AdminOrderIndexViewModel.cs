using System.Collections.Generic;
namespace AswaqnaDAL.ViewModels
{
    public class AdminOrderIndexViewModel
    {
        public string Search { get; set; }
        public int? OwnerId { get; set; }
        public int? ProductId { get; set; }
        public int? TypeId { get; set; }
        public int? GovernorateId { get; set; }
        public string Status { get; set; }
        public string Featured { get; set; }
        public string Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalPages { get; set; }
        public int ResultsCount { get; set; }
        public int TotalListings { get; set; }
        public int ActiveListings { get; set; }
        public int FeaturedListings { get; set; }
        public int ExpiredListings { get; set; }
        public List<OrderViewModel> Items { get; set; } = new List<OrderViewModel>();
        public HashSet<int> VisibleIds { get; set; } = new HashSet<int>();
        public List<AdminOrderOptionViewModel> Owners { get; set; } = new List<AdminOrderOptionViewModel>();
        public List<AdminOrderOptionViewModel> Products { get; set; } = new List<AdminOrderOptionViewModel>();
        public List<AdminOrderOptionViewModel> Types { get; set; } = new List<AdminOrderOptionViewModel>();
        public List<AdminOrderOptionViewModel> Governorates { get; set; } = new List<AdminOrderOptionViewModel>();
    }
    public class AdminOrderOptionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
