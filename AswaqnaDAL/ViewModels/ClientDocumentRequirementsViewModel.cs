using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class ClientDocumentRequirementsViewModel
    {
        public ClientDocumentListViewModel Submissions { get; set; } = new ClientDocumentListViewModel();
        public bool HasClientType { get; set; }
        public string ClientTypeName { get; set; }
        public IEnumerable<ClientTypeDocument> Requirements { get; set; } = new List<ClientTypeDocument>();
    }
}
