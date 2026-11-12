using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace AswaqnaBLL.IRepository
{
    public interface IClientPackageRequestRepository
    {
        IQueryable<ClientPackageRequest> List(int? clientId=null);
        int Submit(int userId,ClientPackageRequestViewModel model);
        void Review(int requestId,int reviewerId,byte[] rowVersion,int decision,string note);
    }
}
