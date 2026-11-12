using AswaqnaDAL.ViewModels;
namespace AswaqnaBLL.IRepository
{
    public interface IOrderHistoryRepository
    {
        OrderHistoryListViewModel List(int? clientId,string search,bool deletedOnly,int page);
        OrderHistoryDetailsViewModel Details(int originalOrderId,int page);
    }
}
