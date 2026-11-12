using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class ClientDocumentListViewModel
    {
        public List<ClientDocument> Documents { get; set; } = new List<ClientDocument>();
        public List<int> LatestIds { get; set; } = new List<int>();
        public int Page { get; set; }
        public bool HasNext { get; set; }
    }
}
