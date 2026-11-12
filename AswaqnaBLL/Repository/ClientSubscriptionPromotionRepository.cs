using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public partial class ClientSubscriptionRepository
    {
        private ClientUserContext PromotionActor(ClientUserContext actor)
        {
            if(actor?.Client==null)throw new ValidationException(ValidationMessages.PromotionAccessDenied);
            var current=new ClientUserRepository(db).Resolve(actor.UserId,actor.IsAdmin,actor.Client.Id);
            if(current==null || current.Client.Id!=actor.Client.Id || !current.CanManagePromotions)
                throw new ValidationException(ValidationMessages.PromotionAccessDenied);
            return current;
        }
        private Orders PromotionOrder(int clientId,int orderId)
        {
            var order=db.Orders.AsNoTracking().FirstOrDefault(o=>o.Id==orderId && o.ClientId==clientId);
            if(order==null)throw new ValidationException(ValidationMessages.PromotionUnavailable);
            return order;
        }
        private string PromotionProblem(Orders order,CLientFeatureSubscription sub,PromotionProduct product,DateTime at)
        {
            if(product==null || !product.State)return ValidationMessages.PromotionProductInvalid;
            if(sub==null || sub.IsFreePlan || sub.StartDate>at || sub.EndDate<=at)return ValidationMessages.PromotionPaidRequired;
            if(!db.AppUsers.Any(u=>u.Id==order.User_Id && u.State==true) || !VisibleOrders(at).Any(o=>o.Id==order.Id))return ValidationMessages.PromotionUnavailable;
            if(db.OrderPromotions.Any(p=>p.OrderId==order.Id && p.StoppedOn==null && p.StartsOn<=at && p.EndsOn>at))return ValidationMessages.PromotionAlreadyActive;
            if(!order.DateOut.HasValue || at.AddDays(product.DurationDays)>order.DateOut.Value.Date.AddDays(1) || at.AddDays(product.DurationDays)>sub.EndDate)
                return ValidationMessages.PromotionTermTooLong;
            if(Balance(sub,at)<product.CreditCost)return ValidationMessages.PromotionInsufficient;
            return null;
        }
        public OrderPromotionQuoteViewModel PromotionQuote(ClientUserContext actor,int orderId,int productId=0,DateTime? now=null)
        {
            var at=now??DateTime.UtcNow;actor=PromotionActor(actor);var order=PromotionOrder(actor.Client.Id,orderId);
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            LockClient(actor.Client.Id);ReconcileFallback(actor.Client.Id,at);var sub=Current(actor.Client.Id);Grant(sub,at);
            var products=db.PromotionProducts.AsNoTracking().Where(p=>p.State).OrderBy(p=>p.CreditCost).ThenBy(p=>p.DurationDays).ThenBy(p=>p.Id).ToList();
            var product=productId==0?products.FirstOrDefault():products.FirstOrDefault(p=>p.Id==productId);
            var error=PromotionProblem(order,sub,product,at);
            var quote=new OrderPromotionQuoteViewModel
            {
                ClientId=actor.Client.Id,OrderTitle=order.Title,Balance=Balance(sub,at),StartsOn=at,
                EndsOn=at.AddDays(product?.DurationDays??0),CanPromote=error==null,Error=error,Product=product,Products=products,
                CurrentPromotion=db.OrderPromotions.AsNoTracking().FirstOrDefault(p=>p.OrderId==orderId && p.StoppedOn==null && p.EndsOn>at),
                Request=new OrderPromotionViewModel{OrderId=orderId,PromotionProductId=product?.Id??0,ExpectedCreditCost=product?.CreditCost??0,ExpectedDurationDays=product?.DurationDays??0}
            };
            transaction?.Commit();return quote;
        }
        public OrderPromotion PromoteOrder(ClientUserContext actor,OrderPromotionViewModel request,DateTime? now=null)
        {
            var at=now??DateTime.UtcNow;actor=PromotionActor(actor);
            var key=Key("promote:",request.OperationKey);
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            LockClient(actor.Client.Id);actor=PromotionActor(actor);
            var previous=db.OrderPromotions.AsNoTracking().FirstOrDefault(p=>p.OperationKey==key);
            if(previous!=null)
            {
                if(previous.ClientId!=actor.Client.Id || previous.OrderId!=request.OrderId || previous.PromotionProductId!=request.PromotionProductId ||
                    previous.CreditCost!=request.ExpectedCreditCost || previous.DurationDays!=request.ExpectedDurationDays || previous.CreatedByUserId!=actor.UserId)
                    throw new ValidationException(ValidationMessages.PromotionRequestInvalid);
                transaction?.Commit();return previous;
            }
            var order=PromotionOrder(actor.Client.Id,request.OrderId);
            var product=db.PromotionProducts.AsNoTracking().FirstOrDefault(p=>p.Id==request.PromotionProductId && p.State);
            if(product==null)throw new ValidationException(ValidationMessages.PromotionProductInvalid);
            if(product.CreditCost!=request.ExpectedCreditCost || product.DurationDays!=request.ExpectedDurationDays)
                throw new ValidationException(ValidationMessages.PromotionTermsChanged);
            ReconcileFallback(actor.Client.Id,at);var sub=Current(actor.Client.Id);Grant(sub,at);
            var error=PromotionProblem(order,sub,product,at);if(error!=null)throw new ValidationException(error);
            var period=Period(sub,at);
            var debit=new PromotionCreditLedger{ClientId=actor.Client.Id,ClientSubscriptionId=sub.ID,PeriodStart=period.Start,ExpiresOn=period.End,
                Delta=-product.CreditCost,ReasonCode="OrderPromotion",Note=order.Title.Length>1000?order.Title.Substring(0,1000):order.Title,OperationKey=key,CreatedByUserId=actor.UserId,CreatedOn=at};
            db.PromotionCreditLedgers.Add(debit);db.SaveChanges();
            var promotion=new OrderPromotion{OrderId=order.Id,OriginalOrderId=order.Id,OrderTitle=order.Title,ClientId=actor.Client.Id,ClientSubscriptionId=sub.ID,PromotionProductId=product.Id,
                CreditLedgerId=debit.Id,ProductName=product.Name,ProductNameEn=product.NameEn,CreditCost=product.CreditCost,DurationDays=product.DurationDays,
                StartsOn=at,EndsOn=at.AddDays(product.DurationDays),AccessEndsOn=sub.EndDate.Value,CreatedByUserId=actor.UserId,OperationKey=key};
            db.OrderPromotions.Add(promotion);db.SaveChanges();transaction?.Commit();return promotion;
        }
        public void StopPromotion(ClientUserContext actor,int promotionId,DateTime? now=null)
        {
            var at=now??DateTime.UtcNow;actor=PromotionActor(actor);
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(IsolationLevel.Serializable):null;
            LockClient(actor.Client.Id);actor=PromotionActor(actor);
            var row=db.OrderPromotions.FirstOrDefault(p=>p.Id==promotionId && p.ClientId==actor.Client.Id);
            if(row==null)throw new ValidationException(ValidationMessages.PromotionAccessDenied);
            if(row.StoppedOn==null){row.StoppedOn=at;row.StoppedByUserId=actor.UserId;db.SaveChanges();}
            transaction?.Commit();
        }
        public IQueryable<Orders> FeaturedOrders(DateTime? now=null)
        {
            var at=now??DateTime.UtcNow;
            return VisibleOrders(at).Where(o=>o.AppUsers.State==true && o.OrderPromotions.Any(p=>p.StoppedOn==null && p.StartsOn<=at && p.EndsOn>at && p.AccessEndsOn>at));
        }
    }
}
