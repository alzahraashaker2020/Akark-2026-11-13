using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using AswaqnaDAL.Resources;
using Microsoft.EntityFrameworkCore;
namespace AswaqnaBLL.Repository
{
    public partial class UserRequest1
    {
        private AppUsers InterestUser(int id)
        {
            var user=db.AppUsers.AsNoTracking().FirstOrDefault(u=>u.Id==id && u.State==true);
            if(user==null)throw new ValidationException(ValidationMessages.InterestAccessDenied);
            return user;
        }
        private IQueryable<UserRequest> InterestScope(int userId)
        {
            var user=InterestUser(userId);var rows=db.UserRequests.AsQueryable();
            if(user.RoleId==1)return rows;
            if(user.RoleId==3)return rows.Where(r=>r.UserId==userId);
            var actor=new ClientUserRepository(db).Resolve(userId);
            if(actor==null || !actor.CanManageInterests || actor.Client.User.State!=true || (user.RoleId!=2 && user.RoleId!=5))
                throw new ValidationException(ValidationMessages.InterestAccessDenied);
            // Previous request forms supplied ClientId from a user id. They are admin/customer read-only, never attributed to another merchant.
            return rows.Where(r=>r.IsInterest && r.ClientId==actor.Client.Id);
        }
        public bool CanUseInterests(int userId)
        {try{InterestScope(userId);return true;}catch(ValidationException){return false;}}
        private Orders AvailableInterestOrder(int orderId,int userId)
        {
            var order=new ClientSubscriptionRepository(db).VisibleOrders().FirstOrDefault(o=>o.Id==orderId);
            if(order==null || (order.Type_Id!=1 && order.Type_Id!=2))throw new ValidationException(ValidationMessages.InterestUnavailable);
            if(order.User_Id==userId)throw new ValidationException(ValidationMessages.InterestSelfDenied);
            return order;
        }
        private void RequireCustomer(int userId)
        {if(InterestUser(userId).RoleId!=3)throw new ValidationException(ValidationMessages.InterestAccountInactive);}
        public int? ExistingInterest(int userId,int orderId)
        {RequireCustomer(userId);return db.UserRequests.Where(r=>r.IsInterest && r.UserId==userId && r.OrderId==orderId).Select(r=>(int?)r.RequestId).FirstOrDefault();}
        public UserRequestCreateViewModel InterestQuote(int userId,int orderId)
        {RequireCustomer(userId);var order=AvailableInterestOrder(orderId,userId);return new UserRequestCreateViewModel{OrderId=order.Id,OrderTitle=order.Title,InterestType=order.Type_Id};}
        public int CreateInterest(int userId,UserRequestCreateViewModel model)
        {
            RequireCustomer(userId);var body=model.Message?.Trim();
            if(body?.Length>2000)throw new ValidationException(ValidationMessages.InterestMessageLength);
            using var transaction=db.Database.BeginTransaction(IsolationLevel.Serializable);
            // A single requester lock serializes duplicate sends for the same listing, including concurrent browser submissions.
            db.Database.ExecuteSqlInterpolated($"SELECT Id FROM dbo.AppUsers WITH (UPDLOCK,HOLDLOCK) WHERE Id={userId}");
            RequireCustomer(userId);
            var existing=db.UserRequests.FirstOrDefault(r=>r.IsInterest && r.UserId==userId && r.OrderId==model.OrderId);
            if(existing!=null){transaction.Commit();return existing.RequestId;}
            var order=AvailableInterestOrder(model.OrderId,userId);
            var merchant=db.Clients.AsNoTracking().FirstOrDefault(c=>c.UserId==order.User_Id && !c.DeleteState && (!order.ClientId.HasValue || c.Id==order.ClientId));
            if(merchant==null)throw new ValidationException(ValidationMessages.InterestUnavailable);
            var now=DateTime.UtcNow;
            var request=new UserRequest{UserId=userId,ClientId=merchant.Id,OrderId=order.Id,OriginalOrderId=order.Id,OrderTitle=order.Title,InterestType=order.Type_Id,IsInterest=true,
                Message=body,State=0,SendedOn=now,UpdatedOn=now,UserReadOn=now};
            db.UserRequests.Add(request);db.SaveChanges();
            AddInterestEvent(request,userId,"Created",now);
            if(!string.IsNullOrWhiteSpace(body))db.UserRequestMessages.Add(new UserRequestMessage{RequestId=request.RequestId,SenderId=userId,FromClient=false,Body=body,SentOn=now,OperationKey=Guid.NewGuid().ToString("N")});
            db.SaveChanges();transaction.Commit();return request.RequestId;
        }
        private void AddInterestEvent(UserRequest request,int actorId,string type,DateTime now)
        {db.UserRequestEvents.Add(new UserRequestEvent{RequestId=request.RequestId,ActorId=actorId,EventType=type,OccurredOn=now});}
        private IQueryable<UserRequest> UnreadInterestRows(int userId)
        {
            var customer=InterestUser(userId).RoleId==3;
            return InterestScope(userId).Where(r=>r.IsInterest && (customer?
                (!r.UserReadOn.HasValue || r.UpdatedOn>r.UserReadOn):(!r.ClientReadOn.HasValue || r.UpdatedOn>r.ClientReadOn)));
        }
        public UserRequestUpdateViewModel InterestUpdates(int userId,int id)
        {
            return InterestScope(userId).AsNoTracking().Where(r=>r.RequestId==id && r.IsInterest).Select(r=>new UserRequestUpdateViewModel{
                Status=r.State,LastMessageId=r.Messages.Select(m=>(int?)m.Id).Max()??0,LastEventId=r.Events.Select(e=>(int?)e.Id).Max()??0
            }).FirstOrDefault();
        }
        public int UnreadInterests(int userId)
        {if(InterestUser(userId).RoleId==1)return 0;return UnreadInterestRows(userId).Count();}
        public UserRequestListViewModel Interests(int userId,int? status,int? clientId,int? orderId,int page)
        {
            var user=InterestUser(userId);var rows=InterestScope(userId).AsNoTracking().Include(r=>r.user).Include(r=>r.Client).ThenInclude(c=>c.User).Include(r=>r.Order).AsQueryable();
            if(status.HasValue)rows=rows.Where(r=>r.IsInterest && r.State==status);
            if(clientId.HasValue)rows=rows.Where(r=>r.ClientId==clientId);
            if(orderId.HasValue)rows=rows.Where(r=>r.OriginalOrderId==orderId || (r.OriginalOrderId==null && r.OrderId==orderId));
            var pages=Math.Max(1,(int)Math.Ceiling(rows.Count()/20d));page=Math.Min(Math.Max(1,page),pages);
            return new UserRequestListViewModel{IsCustomer=user.RoleId==3,IsAdmin=user.RoleId==1,Requests=rows.OrderByDescending(r=>r.UpdatedOn??r.SendedOn).ThenByDescending(r=>r.RequestId).Skip((page-1)*20).Take(20).ToList(),Page=page,PageCount=pages,Status=status,ClientId=clientId,OrderId=orderId,UnreadCount=UnreadInterests(userId),Merchants=user.RoleId==1?db.Clients.AsNoTracking().Include(c=>c.User).Where(c=>!c.DeleteState).OrderBy(c=>c.User.RealName).ToList():null};
        }
        public UserRequestThreadViewModel InterestThread(int userId,int id,int? beforeMessageId=null)
        {
            var row=InterestScope(userId).AsNoTracking().Include(r=>r.user).Include(r=>r.Client).ThenInclude(c=>c.User).Include(r=>r.Order).FirstOrDefault(r=>r.RequestId==id);
            if(row==null)return null;
            var user=InterestUser(userId);
            var messages=db.UserRequestMessages.AsNoTracking().Include(m=>m.Sender).Where(m=>m.RequestId==id);
            if(beforeMessageId.HasValue)messages=messages.Where(m=>m.Id<beforeMessageId);
            var list=messages.OrderByDescending(m=>m.Id).Take(50).ToList();list.Reverse();
            return new UserRequestThreadViewModel{Request=row,ActorId=userId,IsAdmin=user.RoleId==1,IsCustomer=user.RoleId==3,
                ListingVisible=row.OrderId.HasValue && new ClientSubscriptionRepository(db).VisibleOrders().Any(o=>o.Id==row.OrderId),
                Messages=list,HasOlder=list.Any() && db.UserRequestMessages.Any(m=>m.RequestId==id && m.Id<list[0].Id),BeforeMessageId=beforeMessageId,
                Events=db.UserRequestEvents.AsNoTracking().Include(e=>e.Actor).Where(e=>e.RequestId==id).OrderBy(e=>e.Id).ToList(),
                Reply=new UserRequestMessageViewModel{RequestId=id,OperationKey=Guid.NewGuid().ToString("N")}};
        }
        private UserRequest LockedInterest(int userId,int id)
        {
            db.Database.ExecuteSqlInterpolated($"SELECT RequestId FROM dbo.UserRequests WITH (UPDLOCK,HOLDLOCK) WHERE RequestId={id}");
            var request=InterestScope(userId).FirstOrDefault(r=>r.RequestId==id && r.IsInterest);
            if(request==null)throw new ValidationException(ValidationMessages.InterestAccessDenied);
            return request;
        }
        public void SendInterestMessage(int userId,UserRequestMessageViewModel model)
        {
            var body=model.Body?.Trim();if(string.IsNullOrWhiteSpace(body))throw new ValidationException(ValidationMessages.InterestMessageRequired);
            if(body.Length>2000)throw new ValidationException(ValidationMessages.InterestMessageLength);
            if(!Guid.TryParseExact(model.OperationKey,"N",out _))throw new ValidationException(ValidationMessages.InterestRequestInvalid);
            using var transaction=db.Database.BeginTransaction(IsolationLevel.Serializable);
            var request=LockedInterest(userId,model.RequestId);var user=InterestUser(userId);
            if(user.RoleId==1)throw new ValidationException(ValidationMessages.InterestAccessDenied);
            var duplicate=db.UserRequestMessages.AsNoTracking().FirstOrDefault(m=>m.OperationKey==model.OperationKey);
            if(duplicate!=null){if(duplicate.RequestId!=request.RequestId || duplicate.SenderId!=userId || duplicate.Body!=body)throw new ValidationException(ValidationMessages.InterestRequestInvalid);transaction.Commit();return;}
            if(!request.UserId.HasValue)throw new ValidationException(ValidationMessages.GuestChatNeedsAccount);
            if(request.State>=2)throw new ValidationException(ValidationMessages.InterestTransitionInvalid);
            var now=DateTime.UtcNow;var fromClient=user.RoleId!=3;
            db.UserRequestMessages.Add(new UserRequestMessage{RequestId=request.RequestId,SenderId=userId,FromClient=fromClient,Body=body,SentOn=now,OperationKey=model.OperationKey});
            if(fromClient && request.State==0){request.State=1;AddInterestEvent(request,userId,"Contacted",now);}
            if(fromClient){request.ReplayedON=now;request.ClientReply=body;request.ClientReadOn=now;}else request.UserReadOn=now;
            request.UpdatedOn=now;db.SaveChanges();transaction.Commit();
        }
        public void ChangeInterestStatus(int userId,int id,int status,byte[] rowVersion)
        {
            using var transaction=db.Database.BeginTransaction(IsolationLevel.Serializable);
            var request=LockedInterest(userId,id);var user=InterestUser(userId);
            if(user.RoleId==1)throw new ValidationException(ValidationMessages.InterestAccessDenied);
            if(rowVersion==null || !request.RowVersion.SequenceEqual(rowVersion))throw new ValidationException(ValidationMessages.InterestStateChanged);
            var customer=user.RoleId==3;
            var allowed=customer? ((status==3 && request.State<2) || (status==0 && request.State==3)):
                ((status==1 && request.State==0) || (status==2 && request.State<2));
            if(!allowed)throw new ValidationException(ValidationMessages.InterestTransitionInvalid);
            if(customer && status==0){if(!request.OrderId.HasValue)throw new ValidationException(ValidationMessages.InterestUnavailable);var listing=AvailableInterestOrder(request.OrderId.Value,userId);if(listing.Type_Id!=request.InterestType)throw new ValidationException(ValidationMessages.InterestUnavailable);}
            var now=DateTime.UtcNow;request.State=status;request.UpdatedOn=now;
            if(customer)request.UserReadOn=now;else request.ClientReadOn=now;
            AddInterestEvent(request,userId,status==3?"Cancelled":status==2?"Closed":status==1?"Contacted":"Reopened",now);
            db.SaveChanges();transaction.Commit();
        }
        public byte[] ReadInterest(int userId,int id,byte[] rowVersion)
        {
            using var transaction=db.Database.BeginTransaction(IsolationLevel.Serializable);
            var request=LockedInterest(userId,id);var user=InterestUser(userId);
            if(user.RoleId==1){transaction.Commit();return request.RowVersion;}
            if(rowVersion==null || !request.RowVersion.SequenceEqual(rowVersion))throw new ValidationException(ValidationMessages.InterestStateChanged);
            var customer=user.RoleId==3;var now=DateTime.UtcNow;
            var unread=db.UserRequestMessages.Where(m=>m.RequestId==id && m.FromClient==customer && m.ReadOn==null).ToList();
            foreach(var message in unread)message.ReadOn=now;
            if(customer)request.UserReadOn=now;else request.ClientReadOn=now;
            // Read receipts never change the business activity timestamp or automatically mark the enquiry contacted.
            db.SaveChanges();transaction.Commit();return request.RowVersion;
        }
    }
}
