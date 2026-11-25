using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public partial class ClientSubscriptionRepository : IClientSubscriptionRepository
    {
        private readonly AswaknaContext db;
        public ClientSubscriptionRepository(AswaknaContext db) { this.db = db; }
        public void LockClient(int clientId)
        {
            if(db.Database.CurrentTransaction == null) throw new InvalidOperationException("A transaction is required for the merchant lock.");
            if(!db.Clients.FromSqlInterpolated($"SELECT * FROM dbo.Clients WITH (UPDLOCK,HOLDLOCK) WHERE id={clientId}").AsNoTracking().Any())
                throw new ValidationException(ValidationMessages.PackageInvalid);
        }
        private CLientFeatureSubscription Current(int clientId)
        { return db.CLientFeatureSubscriptions.AsNoTracking().FirstOrDefault(s => s.CLientID == clientId && s.IsManaged && s.IsActive); }
        private FetureSubscription FreePlan()
        { return db.FetureSubscriptions.AsNoTracking().FirstOrDefault(p => p.IsConfigured && p.State && p.IsDefaultFree); }
        public ClientPackageViewModel Effective(int clientId,DateTime? now = null)
        {
            var at=now??DateTime.UtcNow;var current=Current(clientId);
            var result=new ClientPackageViewModel{ClientId=clientId,Subscription=current};
            if(!db.CLientFeatureSubscriptions.Any(s=>s.CLientID==clientId && s.IsManaged))
            {result.IsLegacy=true;result.CanPublish=true;result.ActiveListingLimit=int.MaxValue;result.TeamMembersLimit=int.MaxValue;result.MaxImages=8;result.ListingDurationDays=30;return result;}
            if(current!=null && current.StartDate<=at && (current.IsFreePlan || current.EndDate>at))
            {
                result.CanPublish=true;result.IsFallback=current.IsFreePlan;
                var liveFree=current.IsFreePlan?FreePlan():null;
                result.ActiveListingLimit=current.IsFreePlan?(liveFree?.ActiveListingLimit??0):current.ActiveListingLimit;
                if(current.IsFreePlan && liveFree==null)result.CanPublish=false;
                result.ListingDurationDays=current.ListingDurationDays;
                result.MaxImages=current.MaxImages;result.TeamMembersLimit=current.TeamMembersLimit;return result;
            }
            var free=db.Clients.Any(c=>c.Id==clientId && c.ClientType.AllowFreePlan)?FreePlan():null;
            result.IsFallback=true;result.ListingDurationDays=free?.ListingDurationDays??30;result.MaxImages=free?.MaxImages??8;result.TeamMembersLimit=free?.TeamMembersLimit??1;
            result.InGrace=current!=null && !current.IsFreePlan && current.EndDate.HasValue && current.EndDate<=at && at<current.EndDate.Value.AddDays(7);
            result.ActiveListingLimit=result.InGrace?current.ActiveListingLimit:free?.ActiveListingLimit??0;
            result.CanPublish=!result.InGrace && free!=null;return result;
        }
        private static string Key(string prefix,string value)
        {if(!Guid.TryParseExact(value,"N",out var id))throw new ValidationException(ValidationMessages.PackageOperationInvalid);return prefix+id.ToString("N");}
        public CLientFeatureSubscription Assign(int clientId,int planId,int months,int? actorId,string operationKey,DateTime? now = null)
        {
            var key=Key("assign:",operationKey);var at=now??DateTime.UtcNow;
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            LockClient(clientId);
            var previous=db.CLientFeatureSubscriptions.AsNoTracking().FirstOrDefault(s=>s.OperationKey==key);
            if(previous!=null)
            {if(previous.CLientID!=clientId || previous.FeatureSUbscriptionID!=planId || previous.BillingPeriodMonths!=months)throw new ValidationException(ValidationMessages.PackageInvalid);transaction?.Commit();return previous;}
            var plan=db.FetureSubscriptions.AsNoTracking().FirstOrDefault(p=>p.Id==planId && p.IsConfigured && p.State);
            if(plan==null || (months!=1 && months!=3 && months!=12))throw new ValidationException(ValidationMessages.PackageInvalid);
            if(!plan.IsDefaultFree && FreePlan()==null)throw new ValidationException(ValidationMessages.PackageFreeRequired);
            if(plan.IsDefaultFree && !db.Clients.Any(c=>c.Id==clientId && c.ClientTypeId!=null && c.ClientType.AllowFreePlan))throw new ValidationException(Labels.FreePlanNotAllowed);
            var snapshot=AssignCore(clientId,plan,months,actorId,key,at);
            transaction?.Commit();return snapshot;
        }
        private CLientFeatureSubscription AssignCore(int clientId,FetureSubscription plan,int months,int? actorId,string key,DateTime at)
        {
            foreach(var old in db.CLientFeatureSubscriptions.Where(s=>s.CLientID==clientId && s.IsManaged && s.IsActive))old.IsActive=false;
            db.SaveChanges();
            var price=months==12?plan.AnnualPrice:months==3?plan.QuarterlyPrice:plan.MonthlyPrice;
            var amount=decimal.Round(price*(1+plan.TaxRate/100m),2,MidpointRounding.AwayFromZero);
            var sub=new CLientFeatureSubscription{CLientID=clientId,FeatureSUbscriptionID=plan.Id,IsManaged=true,IsActive=true,IsFreePlan=plan.IsDefaultFree,
                StartDate=at.Date,EndDate=plan.IsDefaultFree?(DateTime?)null:at.Date.AddMonths(months),BillingPeriodMonths=months,
                PlanName=plan.Name,PlanNameEn=plan.NameEn,Currency=plan.Currency,BaseAmount=price,TaxRate=plan.TaxRate,TotalAmount=amount,
                ActiveListingLimit=plan.ActiveListingLimit,ListingDurationDays=plan.ListingDurationDays,MaxImages=plan.MaxImages,
                TeamMembersLimit=plan.TeamMembersLimit,MonthlyPromotionCredits=plan.MonthlyPromotionCredits,ProjectLimit=plan.ProjectLimit,MonthlyHomepageCredits=plan.MonthlyHomepageCredits,CreatedByUserId=actorId,OperationKey=key,
                TotalValue=(int)decimal.Round(amount,0,MidpointRounding.AwayFromZero),Valuetype="PackageSnapshot"};
            db.CLientFeatureSubscriptions.Add(sub);
            var client=db.Clients.Single(c=>c.Id==clientId);client.SubscrDate=sub.StartDate;client.RenewDate=sub.EndDate??DateTime.MaxValue.Date;client.SubscrTypeByMonths=months;
            db.SaveChanges();
            foreach(var promotion in db.OrderPromotions.Where(p=>p.ClientId==clientId && p.EndsOn>at && p.StoppedOn==null))
                promotion.AccessEndsOn=sub.IsFreePlan?at:sub.EndDate.Value;
            db.SaveChanges();Grant(sub,at);return sub;
        }
        private void ReconcileFallback(int clientId,DateTime at)
        {
            var current=Current(clientId);var free=db.Clients.Any(c=>c.Id==clientId && c.ClientType.AllowFreePlan)?FreePlan():null;
            if(current==null || current.IsFreePlan || !current.EndDate.HasValue || current.EndDate.Value.AddDays(7)>at || free==null)return;
            AssignCore(clientId,free,1,null,"fallback:"+current.ID,at);
        }
        private static (DateTime Start,DateTime End) Period(CLientFeatureSubscription sub,DateTime at)
        {
            var start=sub.StartDate.Value;var months=(at.Year-start.Year)*12+at.Month-start.Month;
            if(start.AddMonths(months)>at)months--;
            months=Math.Max(0,months);var from=start.AddMonths(months);var end=start.AddMonths(months+1);
            if(sub.EndDate.HasValue && sub.EndDate.Value<end)end=sub.EndDate.Value;
            return(from,end);
        }
        private void Grant(CLientFeatureSubscription sub,DateTime at)
        {
            if(sub==null || sub.IsFreePlan || sub.MonthlyPromotionCredits<=0 || sub.StartDate>at || sub.EndDate<=at)return;
            var period=Period(sub,at);var key="grant:"+sub.ID+":"+period.Start.ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture);
            if(db.PromotionCreditLedgers.Any(l=>l.OperationKey==key))return;
            db.PromotionCreditLedgers.Add(new PromotionCreditLedger{ClientId=sub.CLientID,ClientSubscriptionId=sub.ID,PeriodStart=period.Start,ExpiresOn=period.End,
                Delta=sub.MonthlyPromotionCredits,ReasonCode="MonthlyGrant",OperationKey=key,CreatedOn=at});db.SaveChanges();
        }
        private long Balance(CLientFeatureSubscription sub,DateTime at)
        {
            if(sub==null || sub.IsFreePlan || sub.StartDate>at || sub.EndDate<=at)return 0;
            var period=Period(sub,at);
            return db.PromotionCreditLedgers.Where(l=>l.ClientSubscriptionId==sub.ID && l.PeriodStart==period.Start && l.ExpiresOn>at).Select(l=>(long?)l.Delta).Sum()??0;
        }
        public ClientPackageViewModel Summary(int clientId,DateTime? now = null)=>Summary(clientId,now,true);
        public ClientPackageViewModel Summary(int clientId,DateTime? now,bool includeHistory)
        {
            var at=now??DateTime.UtcNow;
            using(var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null)
            {LockClient(clientId);ReconcileFallback(clientId,at);Grant(Current(clientId),at);transaction?.Commit();}
            var result=Effective(clientId,at);var today=at.Date;
            result.MerchantName=db.Clients.Where(c=>c.Id==clientId).Select(c=>c.User.UserName).Single();
            result.ActiveListingsUsed=db.Orders.Count(o=>o.ClientId==clientId && o.State && o.DateIn<=today && o.DateOut>=today);
            result.ActiveSeatsUsed=1+db.ClientUsers.Count(m=>m.ClientId==clientId && m.State && m.User.State==true);
            result.PromotionBalance=Balance(result.Subscription,at);
            if(result.Subscription!=null && !result.Subscription.IsFreePlan && result.Subscription.StartDate<=at && result.Subscription.EndDate>at)
            {var period=Period(result.Subscription,at);result.PeriodStart=period.Start;result.PeriodEnd=period.End;}
            if(includeHistory){result.History=db.CLientFeatureSubscriptions.AsNoTracking().Where(s=>s.CLientID==clientId).OrderByDescending(s=>s.ID).ToList();
            result.CreditHistory=db.PromotionCreditLedgers.AsNoTracking().Where(l=>l.ClientId==clientId).OrderByDescending(l=>l.Id).Take(100).ToList();
            }
            return result;
        }
        public void AdjustCredits(int clientId,int delta,string note,int actorId,string operationKey,DateTime? now = null)
        {
            var at=now??DateTime.UtcNow;var key=Key("adjust:",operationKey);
            if(delta==0 || delta< -1000000 || delta>1000000 || string.IsNullOrWhiteSpace(note) || note.Length>1000)throw new ValidationException(ValidationMessages.PackageCreditInvalid);
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            LockClient(clientId);
            var previous=db.PromotionCreditLedgers.AsNoTracking().FirstOrDefault(l=>l.OperationKey==key);
            if(previous!=null)
            {if(previous.ClientId!=clientId || previous.Delta!=delta || previous.Note!=note.Trim())throw new ValidationException(ValidationMessages.PackageCreditInvalid);transaction?.Commit();return;}
            var sub=Current(clientId);
            if(sub==null || sub.IsFreePlan || sub.StartDate>at || sub.EndDate<=at)throw new ValidationException(ValidationMessages.PackageCreditUnavailable);
            Grant(sub,at);if(Balance(sub,at)+delta<0)throw new ValidationException(ValidationMessages.PackageCreditUnavailable);
            var period=Period(sub,at);
            db.PromotionCreditLedgers.Add(new PromotionCreditLedger{ClientId=clientId,ClientSubscriptionId=sub.ID,PeriodStart=period.Start,ExpiresOn=period.End,
                Delta=delta,ReasonCode="AdminAdjustment",Note=note.Trim(),OperationKey=key,CreatedByUserId=actorId,CreatedOn=at});
            db.SaveChanges();transaction?.Commit();
        }
        public bool IsMemberAllowed(int clientId,int memberId,DateTime? now = null)
        {
            var effective=Effective(clientId,now);if(effective.IsLegacy)return true;
            return db.ClientUsers.Where(m=>m.ClientId==clientId && m.State && m.User.State==true).OrderBy(m=>m.Id)
                .Take(Math.Max(0,effective.TeamMembersLimit-1)).Any(m=>m.Id==memberId);
        }
        public void CheckTeamCapacity(int clientId,bool addingActiveAccount)
        {
            if(!addingActiveAccount)return;
            LockClient(clientId);ReconcileFallback(clientId,DateTime.UtcNow);var effective=Effective(clientId);
            if(!effective.IsLegacy && 1+db.ClientUsers.Count(m=>m.ClientId==clientId && m.State && m.User.State==true)>=effective.TeamMembersLimit)
                throw new ValidationException(ValidationMessages.PackageSeatLimit);
        }
        public void PrepareListing(Orders entity,bool creating,DateTime? now = null)
        {
            var at=now??DateTime.UtcNow;var today=at.Date;Orders original=null;
            if(!creating)
            {original=db.Orders.AsNoTracking().FirstOrDefault(o=>o.Id==entity.Id);if(original==null)throw new ValidationException(ValidationMessages.PackageInvalid);entity.ClientId=original.ClientId;entity.User_Id=original.User_Id;}
            if(!entity.ClientId.HasValue)entity.ClientId=db.Clients.Where(c=>c.UserId==entity.User_Id).Select(c=>(int?)c.Id).FirstOrDefault();
            if(!entity.ClientId.HasValue)return;
            LockClient(entity.ClientId.Value);ReconcileFallback(entity.ClientId.Value,at);var effective=Effective(entity.ClientId.Value,at);
            if(effective.IsLegacy)return;
            if(creating){entity.DateIn=today;entity.DateOut=today.AddDays(effective.ListingDurationDays-1);}
            else{entity.DateIn=original.DateIn;entity.DateOut=original.DateOut;}
            var becomesActive=entity.State && entity.DateIn<=today && entity.DateOut>=today &&
                (creating || !original.State || original.DateIn>today || original.DateOut<today);
            if(becomesActive)
            {
                if(!effective.CanPublish)throw new ValidationException(ValidationMessages.PackagePublishingPaused);
                if(db.Orders.Count(o=>o.ClientId==entity.ClientId && o.Id!=entity.Id && o.State && o.DateIn<=today && o.DateOut>=today)>=effective.ActiveListingLimit)
                    throw new ValidationException(ValidationMessages.PackageActiveLimit);
            }
        }
        public void Republish(int id,int actorId,DateTime? now = null)
        {
            var at=now??DateTime.UtcNow;var today=at.Date;
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            var current=db.Orders.AsNoTracking().SingleOrDefault(o=>o.Id==id);
            if(current==null || !current.ClientId.HasValue)throw new ValidationException(ValidationMessages.PackageInvalid);
            LockClient(current.ClientId.Value);ReconcileFallback(current.ClientId.Value,at);var effective=Effective(current.ClientId.Value,at);
            current=db.Orders.AsNoTracking().Single(o=>o.Id==id);
            if(current.State && current.DateIn<=today && current.DateOut>=today)throw new ValidationException(ValidationMessages.PackageListingStillActive);
            if(!effective.CanPublish)throw new ValidationException(ValidationMessages.PackagePublishingPaused);
            if(!effective.IsLegacy && db.Orders.Count(o=>o.ClientId==current.ClientId && o.Id!=id && o.State && o.DateIn<=today && o.DateOut>=today)>=effective.ActiveListingLimit)
                throw new ValidationException(ValidationMessages.PackageActiveLimit);
            if(!db.AppUsers.Any(u=>u.Id==current.User_Id && u.State==true))throw new ValidationException(ValidationMessages.PackagePublishingPaused);
            var row=db.Orders.Find(id);row.State=true;row.DateIn=today;row.DateOut=today.AddDays(effective.ListingDurationDays-1);row.UpdatedByUserId=actorId;row.UpdatedOn=at;
            var previousOperation=db.OrderHistoryOperation;db.OrderHistoryOperation="Republished";
            try{db.SaveChanges();}finally{db.OrderHistoryOperation=previousOperation;}
            transaction?.Commit();
        }
        public IQueryable<Orders> VisibleOrders(DateTime? now = null)
        {
            var at=now??DateTime.UtcNow;var today=at.Date;
            var active=db.Orders.Where(o=>o.AppUsers.State==true && o.State && o.DateOut!=null && o.DateOut>=today &&
                (!o.ClientId.HasValue || db.Clients.Any(c=>c.Id==o.ClientId && !c.DeleteState)) &&
                (!db.Clients.Any(c=>c.UserId==o.User_Id) || db.Clients.Any(c=>c.UserId==o.User_Id && !c.DeleteState)));
            var managed=db.CLientFeatureSubscriptions.Where(s=>s.IsManaged);
            var entitled=managed.Where(s=>s.IsActive && s.StartDate<=at && (s.IsFreePlan || s.EndDate.Value.AddDays(7)>at));
            var free=db.FetureSubscriptions.Where(p=>p.IsConfigured && p.State && p.IsDefaultFree);
            return active.Include(o=>o.OrderPromotions.Where(p=>p.StoppedOn==null && p.StartsOn<=at && p.EndsOn>at && p.AccessEndsOn>at)).Where(o=>!o.ClientId.HasValue || !managed.Any(s=>s.CLientID==o.ClientId) ||
                (o.DateIn<=today && entitled.Any(s=>s.CLientID==o.ClientId &&
                    (s.IsFreePlan?free.Any(p=>active.Count(n=>n.ClientId==o.ClientId && n.DateIn<=today && (n.DateIn>o.DateIn || (n.DateIn==o.DateIn && n.Id>o.Id)))<p.ActiveListingLimit):active.Count(n=>n.ClientId==o.ClientId && n.DateIn<=today && (n.DateIn>o.DateIn || (n.DateIn==o.DateIn && n.Id>o.Id)))<s.ActiveListingLimit))) ||
                (o.DateIn<=today && !entitled.Any(s=>s.CLientID==o.ClientId) && free.Any(p=>
                    active.Count(n=>n.ClientId==o.ClientId && n.DateIn<=today && (n.DateIn>o.DateIn || (n.DateIn==o.DateIn && n.Id>o.Id)))<p.ActiveListingLimit)));
        }
    }
}
