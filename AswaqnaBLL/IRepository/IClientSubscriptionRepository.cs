using System;
using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace AswaqnaBLL.IRepository
{
    public interface IClientSubscriptionRepository
    {
        ClientPackageViewModel Effective(int clientId, DateTime? now = null);
        ClientPackageViewModel Summary(int clientId, DateTime? now = null);
        ClientPackageViewModel Summary(int clientId,DateTime? now,bool includeHistory);
        CLientFeatureSubscription Assign(int clientId,int planId,int months,int? actorId,string operationKey,DateTime? now = null);
        void AdjustCredits(int clientId,int delta,string note,int actorId,string operationKey,DateTime? now = null);
        void LockClient(int clientId);
        void CheckTeamCapacity(int clientId,bool addingActiveAccount);
        bool IsMemberAllowed(int clientId,int memberId,DateTime? now = null);
        void PrepareListing(Orders entity,bool creating,DateTime? now = null);
        void Republish(int id,int actorId,DateTime? now = null);
        OrderPromotionQuoteViewModel PromotionQuote(ClientUserContext actor,int orderId,int productId=0,DateTime? now=null);
        OrderPromotion PromoteOrder(ClientUserContext actor,OrderPromotionViewModel request,DateTime? now=null);
        void StopPromotion(ClientUserContext actor,int promotionId,DateTime? now=null);
        IQueryable<Orders> FeaturedOrders(DateTime? now=null);
        IQueryable<Orders> VisibleOrders(DateTime? now = null);
    }
}
