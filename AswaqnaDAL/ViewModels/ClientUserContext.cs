using AswaqnaDAL.Models;
namespace AswaqnaDAL.ViewModels
{
    public class ClientUserContext
    {
        public int UserId { get; set; }
        public Clients Client { get; set; }
        public ClientUsers Member { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsOwner { get; set; }
        public bool CanManageUsers => IsAdmin || IsOwner || Member?.ClientUserRole.CanManageUsers == true;
        public bool CanManageOrders => IsAdmin || IsOwner || Member?.ClientUserRole.CanManageOrders == true;
        public bool CanManagePromotions => IsAdmin || IsOwner || Member?.ClientUserRole.CanManagePromotions == true;
        public bool CanManageInterests => IsAdmin || IsOwner || Member?.ClientUserRole.CanManageInterests == true;
        public bool CanManageDocuments => IsAdmin || IsOwner || Member?.ClientUserRole.CanManageDocuments == true;
    }
}
