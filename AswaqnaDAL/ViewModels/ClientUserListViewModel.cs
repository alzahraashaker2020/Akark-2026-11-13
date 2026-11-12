using System.Collections.Generic;
using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class ClientUserListViewModel
    {
        public HashSet<int> AllowedMemberIds { get; set; } = new HashSet<int>();
        public ClientUserContext Context { get; set; }
        public IEnumerable<ClientUsers> Members { get; set; } = new List<ClientUsers>();
    }
}
