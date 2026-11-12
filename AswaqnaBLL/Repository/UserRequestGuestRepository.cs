using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using AswaqnaDAL.Resources;
using Microsoft.EntityFrameworkCore;
namespace AswaqnaBLL.Repository
{
    public partial class UserRequest1
    {
        private static bool ValidVisitor(string hash)=>hash!=null && Regex.IsMatch(hash,@"\A[A-F0-9]{64}\z");
        public GuestInterestViewModel GuestInterestQuote(int orderId)
        {var order=AvailableInterestOrder(orderId,0);return new GuestInterestViewModel{OrderId=order.Id,OrderTitle=order.Title,InterestType=order.Type_Id};}
        public int? ExistingGuestInterest(string visitorHash,int orderId)
        {if(!ValidVisitor(visitorHash))return null;return db.UserRequests.Where(r=>r.IsInterest && r.UserId==null && r.GuestAccessHash==visitorHash && r.OrderId==orderId).Select(r=>(int?)r.RequestId).FirstOrDefault();}
        public UserRequest GuestInterest(string visitorHash,int id)
        {if(!ValidVisitor(visitorHash))return null;return db.UserRequests.AsNoTracking().FirstOrDefault(r=>r.RequestId==id && r.IsInterest && r.UserId==null && r.GuestAccessHash==visitorHash);}
        public int CreateGuestInterest(GuestInterestViewModel model,string visitorHash)
        {
            if(!ValidVisitor(visitorHash))throw new ValidationException(ValidationMessages.GuestProofInvalid);
            var name=model.ContactName?.Trim();var phone=model.ContactPhone?.Trim();var email=model.ContactEmail?.Trim();var body=model.Message?.Trim();
            if(string.IsNullOrWhiteSpace(name))throw new ValidationException(ValidationMessages.GuestNameRequired);
            if(name.Length>100)throw new ValidationException(ValidationMessages.GuestNameLength);
            if(string.IsNullOrWhiteSpace(phone))throw new ValidationException(ValidationMessages.GuestPhoneRequired);
            if(!Regex.IsMatch(phone,@"^\+?[0-9][0-9 ()-]{5,23}$") || phone.Count(char.IsDigit)<7 || phone.Count(char.IsDigit)>15)throw new ValidationException(ValidationMessages.GuestPhoneInvalid);
            if(!string.IsNullOrEmpty(email) && (email.Length>254 || !new EmailAddressAttribute().IsValid(email)))throw new ValidationException(ValidationMessages.GuestEmailInvalid);
            if(!model.ContactConsent)throw new ValidationException(ValidationMessages.GuestConsentRequired);
            if(body?.Length>2000)throw new ValidationException(ValidationMessages.InterestMessageLength);
            using var transaction=db.Database.BeginTransaction(IsolationLevel.Serializable);
            // A database application lock serializes anonymous duplicate submissions without creating a user account.
            db.Database.ExecuteSqlInterpolated($"DECLARE @result int; EXEC @result=sys.sp_getapplock @Resource={visitorHash},@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; IF @result<0 THROW 51004,'Guest request lock unavailable.',1;");
            var existing=ExistingGuestInterest(visitorHash,model.OrderId);if(existing.HasValue){transaction.Commit();return existing.Value;}
            var order=AvailableInterestOrder(model.OrderId,0);
            var merchant=db.Clients.AsNoTracking().FirstOrDefault(c=>c.UserId==order.User_Id && !c.DeleteState && (!order.ClientId.HasValue || c.Id==order.ClientId));
            if(merchant==null)throw new ValidationException(ValidationMessages.InterestUnavailable);
            var now=DateTime.UtcNow;
            var row=new UserRequest{UserId=null,ClientId=merchant.Id,OrderId=order.Id,OriginalOrderId=order.Id,OrderTitle=order.Title,InterestType=order.Type_Id,IsInterest=true,
                ContactName=name,ContactPhone=Regex.Replace(phone,@"[ ()-]",""),ContactEmail=string.IsNullOrEmpty(email)?null:email,ContactConsentOn=now,GuestAccessHash=visitorHash,
                Message=body,State=0,SendedOn=now,UpdatedOn=now};
            db.UserRequests.Add(row);db.SaveChanges();
            db.UserRequestEvents.Add(new UserRequestEvent{RequestId=row.RequestId,ActorId=null,EventType="Created",OccurredOn=now});
            if(!string.IsNullOrWhiteSpace(body))db.UserRequestMessages.Add(new UserRequestMessage{RequestId=row.RequestId,SenderId=null,FromClient=false,Body=body,SentOn=now,OperationKey=Guid.NewGuid().ToString("N")});
            db.SaveChanges();transaction.Commit();return row.RequestId;
        }
        public int ClaimGuestInterest(int userId,int id,string visitorHash)
        {
            RequireCustomer(userId);if(!ValidVisitor(visitorHash))throw new ValidationException(ValidationMessages.GuestProofInvalid);
            // Reuse the caller's registration transaction so account creation and linking succeed or fail together.
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            db.Database.ExecuteSqlInterpolated($"SELECT Id FROM dbo.AppUsers WITH (UPDLOCK,HOLDLOCK) WHERE Id={userId}");
            db.Database.ExecuteSqlInterpolated($"SELECT RequestId FROM dbo.UserRequests WITH (UPDLOCK,HOLDLOCK) WHERE RequestId={id}");
            var row=db.UserRequests.FirstOrDefault(r=>r.RequestId==id && r.IsInterest);
            if(row?.UserId==userId){transaction?.Commit();return id;}
            if(row==null || row.UserId.HasValue || row.GuestAccessHash!=visitorHash)throw new ValidationException(ValidationMessages.GuestProofInvalid);
            if(row.OrderId.HasValue)
            {
                var previous=db.UserRequests.FirstOrDefault(r=>r.IsInterest && r.UserId==userId && r.OrderId==row.OrderId);
                // No silent merge: existing authenticated enquiries stay separate from guest contact submissions.
                if(previous!=null){transaction?.Commit();return previous.RequestId;}
            }
            row.UserId=userId;row.GuestAccessHash=null;row.UserReadOn=DateTime.UtcNow;row.UpdatedOn=DateTime.UtcNow;
            db.UserRequestEvents.Add(new UserRequestEvent{RequestId=id,ActorId=userId,EventType="AccountLinked",OccurredOn=DateTime.UtcNow});
            db.SaveChanges();transaction?.Commit();return id;
        }
    }
}
