using System;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace AswaqnaBLL.Repository
{
    public class OrderHistoryRepository : IOrderHistoryRepository
    {
        readonly AswaknaContext db;
        public OrderHistoryRepository(AswaknaContext db){this.db=db;}
        IQueryable<OrderHistory> Query()=>db.OrderHistories.AsNoTracking().Include(h=>h.OwnerUser).Include(h=>h.ActorUser);
        public OrderHistoryListViewModel List(int? clientId,string search,bool deletedOnly,int page)
        {
            var rows=Query().Where(h=>!db.OrderHistories.Any(n=>n.OriginalOrderId==h.OriginalOrderId && n.Id>h.Id));
            if(clientId.HasValue){var owner=db.Clients.Where(c=>c.Id==clientId).Select(c=>c.UserId).FirstOrDefault();rows=rows.Where(h=>h.ClientId==clientId || (h.ClientId==null && h.OwnerUserId==owner));}
            if(!string.IsNullOrWhiteSpace(search))rows=rows.Where(h=>h.OrderTitle.Contains(search));
            if(deletedOnly)rows=rows.Where(h=>h.OrderId==null);
            var pages=Math.Max(1,(int)Math.Ceiling(rows.Count()/20d));page=Math.Min(Math.Max(1,page),pages);
            return new OrderHistoryListViewModel{Listings=rows.OrderByDescending(h=>h.Id).Skip((page-1)*20).Take(20).ToList(),Clients=db.Clients.AsNoTracking().Include(c=>c.User).Where(c=>!c.DeleteState).OrderBy(c=>c.Id).ToList(),Search=search,ClientId=clientId,DeletedOnly=deletedOnly,Page=page,PageCount=pages};
        }
        public OrderHistoryDetailsViewModel Details(int originalOrderId,int page)
        {
            var rows=Query().Where(h=>h.OriginalOrderId==originalOrderId);var latest=rows.OrderByDescending(h=>h.Id).FirstOrDefault();if(latest==null)return null;
            var pages=Math.Max(1,(int)Math.Ceiling(rows.Count()/30d));page=Math.Min(Math.Max(1,page),pages);
            var enquiries=db.UserRequests.AsNoTracking().Where(r=>r.OriginalOrderId==originalOrderId || (r.OriginalOrderId==null && r.OrderId==originalOrderId));
            return new OrderHistoryDetailsViewModel{Latest=latest,BeforeTracking=rows.Any(h=>h.Action=="Baseline"),Visible=latest.OrderId.HasValue && new ClientSubscriptionRepository(db).VisibleOrders().Any(o=>o.Id==latest.OrderId),Page=page,PageCount=pages,
                History=rows.OrderByDescending(h=>h.Id).Skip((page-1)*30).Take(30).ToList(),InterestCount=enquiries.Count(),
                Interests=enquiries.OrderByDescending(r=>r.RequestId).Take(20).Select(r=>new OrderHistoryEnquiryViewModel{RequestId=r.RequestId,Name=r.UserId.HasValue?(r.user.RealName??r.user.UserName):r.ContactName,
                    InterestType=r.InterestType,State=r.State,IsInterest=r.IsInterest,SentOn=r.SendedOn,FirstMessageOn=r.Messages.Min(m=>(DateTime?)m.SentOn),LastMessageOn=r.Messages.Max(m=>(DateTime?)m.SentOn),MessageCount=r.IsInterest?r.Messages.Count():((r.Message!=null && r.Message!="")?1:0)+((r.ClientReply!=null && r.ClientReply!="")?1:0)}).ToList(),
                Promotions=db.OrderPromotions.AsNoTracking().Where(p=>p.OriginalOrderId==originalOrderId || (p.OriginalOrderId==null && p.OrderId==originalOrderId)).OrderByDescending(p=>p.Id).Take(20).ToList()};
        }
    }
}
