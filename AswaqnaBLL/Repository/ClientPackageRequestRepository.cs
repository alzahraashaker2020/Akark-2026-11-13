using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace AswaqnaBLL.Repository
{
    public class ClientPackageRequestRepository : IClientPackageRequestRepository
    {
        private readonly AswaknaContext db;
        public ClientPackageRequestRepository(AswaknaContext db){this.db=db;}
        public IQueryable<ClientPackageRequest> List(int? clientId=null){var query=db.ClientPackageRequests.AsNoTracking().Include(r=>r.Client).ThenInclude(c=>c.User);return clientId.HasValue?query.Where(r=>r.ClientId==clientId):query;}
        private static decimal Price(FetureSubscription p,int months)=>months==1?p.MonthlyPrice:months==3?p.QuarterlyPrice:p.AnnualPrice;
        public int Submit(int userId,ClientPackageRequestViewModel model)
        {
            var actor=new ClientUserRepository(db).Resolve(userId);
            if(actor?.IsOwner!=true || actor.Client.User.RoleId!=2 || actor.Client.User.State!=true || !Guid.TryParseExact(model.OperationKey,"N",out var unused) || !new[]{1,3,12}.Contains(model.BillingPeriodMonths))throw new ValidationException(Labels.PackageUpgradeInvalid);
            using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);var subscriptions=new ClientSubscriptionRepository(db);subscriptions.LockClient(actor.Client.Id);
            var key="package-request:"+model.OperationKey;
            var existing=db.ClientPackageRequests.FirstOrDefault(r=>r.OperationKey==key);if(existing!=null){if(existing.ClientId!=actor.Client.Id)throw new ValidationException(Labels.PackageUpgradeInvalid);transaction.Commit();return existing.Id;}
            if(db.ClientPackageRequests.Any(r=>r.ClientId==actor.Client.Id && r.Status==0))throw new ValidationException(Labels.PackageUpgradePending);
            var plan=db.FetureSubscriptions.FirstOrDefault(p=>p.Id==model.PlanId && p.State && p.IsConfigured);
            if(plan==null || db.CLientFeatureSubscriptions.Any(s=>s.CLientID==actor.Client.Id && s.IsActive && s.IsManaged && s.FeatureSUbscriptionID==plan.Id))throw new ValidationException(Labels.PackageUpgradeInvalid);
            if(plan.IsDefaultFree && !db.Clients.Any(c=>c.Id==actor.Client.Id && c.ClientType.AllowFreePlan))throw new ValidationException(Labels.FreePlanNotAllowed);
            var price=Price(plan,model.BillingPeriodMonths);
            if(price!=model.QuotedPrice || plan.TaxRate!=model.QuotedTax || plan.Currency!=model.QuotedCurrency)throw new ValidationException(Labels.PackageUpgradeQuoteChanged);
            var request=new ClientPackageRequest{ClientId=actor.Client.Id,RequestedByUserId=userId,PlanId=plan.Id,PlanName=plan.Name,PlanNameEn=plan.NameEn,Currency=plan.Currency,BillingPeriodMonths=model.BillingPeriodMonths,PriceBeforeTax=price,TaxRate=plan.TaxRate,TotalAmount=Math.Round(price*(1+plan.TaxRate/100),2,MidpointRounding.AwayFromZero),OperationKey=key,CreatedOn=DateTime.UtcNow,Status=0};
            db.ClientPackageRequests.Add(request);db.SaveChanges();transaction.Commit();return request.Id;
        }
        public void Review(int requestId,int reviewerId,byte[] rowVersion,int decision,string note)
        {
            if(!db.AppUsers.Any(u=>u.Id==reviewerId && u.RoleId==1 && u.State==true) || (decision!=1 && decision!=2) || rowVersion?.Length!=8)throw new ValidationException(Labels.PackageUpgradeInvalid);
            if(note?.Length>1000)throw new ValidationException(ValidationMessages.DocumentNoteLength);
            if(decision==2 && string.IsNullOrWhiteSpace(note))throw new ValidationException(Labels.PackageUpgradeReasonRequired);
            using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            var request=db.ClientPackageRequests.Include(r=>r.Client).ThenInclude(c=>c.User).FirstOrDefault(r=>r.Id==requestId);
            if(request==null || request.Status!=0 || !request.RowVersion.SequenceEqual(rowVersion))throw new ValidationException(Labels.PackageUpgradeStatusChanged);
            var subscriptions=new ClientSubscriptionRepository(db);subscriptions.LockClient(request.ClientId);
            if(decision==1)
            {
                var plan=db.FetureSubscriptions.FirstOrDefault(p=>p.Id==request.PlanId && p.State && p.IsConfigured);
                if(request.Client.DeleteState || request.Client.User.State!=true || plan==null || Price(plan,request.BillingPeriodMonths)!=request.PriceBeforeTax || plan.TaxRate!=request.TaxRate || plan.Currency!=request.Currency)throw new ValidationException(Labels.PackageUpgradeQuoteChanged);
                if(db.CLientFeatureSubscriptions.Any(s=>s.CLientID==request.ClientId && s.IsActive && s.IsManaged && s.FeatureSUbscriptionID==request.PlanId))throw new ValidationException(Labels.PackageUpgradeInvalid);
                request.ClientSubscriptionId=subscriptions.Assign(request.ClientId,request.PlanId,request.BillingPeriodMonths,reviewerId,request.OperationKey.Substring("package-request:".Length)).ID;
            }
            db.Entry(request).Property(r=>r.RowVersion).OriginalValue=rowVersion;request.Status=decision;request.ReviewedOn=DateTime.UtcNow;request.ReviewedByUserId=reviewerId;request.ReviewNote=note?.Trim();db.SaveChanges();transaction.Commit();
        }
    }
}
