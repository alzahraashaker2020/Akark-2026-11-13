using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
namespace AswaqnaDAL.Models
{
    public partial class AswaknaContext
    {
        // Set only by authenticated server-side filters, never from a posted listing owner id.
        public int? OrderHistoryActorId { get; set; }
        public string OrderHistoryOperation { get; set; }
        public string OrderHistorySource { get; set; } = "System";
        // Isolated fixture cleanup only; application request handlers never enable this.
        public bool SuppressOrderHistory { get; set; }
        public override int SaveChanges()=>SaveChanges(true);
        public override int SaveChanges(bool acceptAllChangesOnSuccess)=>SaveWithOrderHistory(acceptAllChangesOnSuccess,false,CancellationToken.None).GetAwaiter().GetResult();
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken=default)=>SaveChangesAsync(true,cancellationToken);
        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,CancellationToken cancellationToken=default)=>SaveWithOrderHistory(acceptAllChangesOnSuccess,true,cancellationToken);
        sealed class PendingOrder
        {
            public Orders Order;
            public EntityEntry<Orders> Entry;
            public EntityState State;
            public PropertyValues Before;
            public HashSet<string> Fields = new HashSet<string>();
        }
        static readonly Dictionary<string,string> HistoryFields=new Dictionary<string,string>{
            ["Title"]="Title",["Description"]="Description",["Value"]="Price",["State"]="Status",["Area_Id"]="Location",["Latute"]="Location",["Longute"]="Location",
            ["Type_Id"]="Operation",["Product_Id"]="Category",["DateIn"]="Dates",["DateOut"]="Dates",["User_Id"]="Owner",["ClientId"]="Owner"};
        async Task<int> SaveWithOrderHistory(bool accept,bool asynchronous,CancellationToken token)
        {
            ChangeTracker.DetectChanges();
            PrepareAccountSecurity();
            if(SuppressOrderHistory)return asynchronous?await base.SaveChangesAsync(accept,token):base.SaveChanges(accept);
            // Preserve immutable listing references for conversations/promotions after ON DELETE SET NULL.
            foreach(var e in ChangeTracker.Entries<UserRequest>().Where(e=>e.State==EntityState.Added))if(e.Entity.OriginalOrderId==null)e.Entity.OriginalOrderId=e.Entity.OrderId;
            foreach(var e in ChangeTracker.Entries<OrderPromotion>().Where(e=>e.State==EntityState.Added))if(e.Entity.OriginalOrderId==null)e.Entity.OriginalOrderId=e.Entity.OrderId;
            var orders=ChangeTracker.Entries<Orders>().Where(e=>e.State==EntityState.Added || e.State==EntityState.Modified || e.State==EntityState.Deleted).ToList();
            var childFields=new Dictionary<int,HashSet<string>>();
            void Child(int id,string field){if(id<=0)return;if(!childFields.TryGetValue(id,out var set)){set=new HashSet<string>();childFields[id]=set;}set.Add(field);}
            foreach(var e in ChangeTracker.Entries<ImageOrder>().Where(e=>e.State==EntityState.Added || e.State==EntityState.Modified || e.State==EntityState.Deleted))
            {Child(e.Entity.ImageOrderId,"Photos");if(e.State!=EntityState.Added)Child((int)e.OriginalValues[nameof(AswaqnaDAL.Models.ImageOrder.ImageOrderId)],"Photos");}
            foreach(var e in ChangeTracker.Entries<FaildsOrder>().Where(e=>e.State==EntityState.Added || e.State==EntityState.Modified || e.State==EntityState.Deleted))
            {Child(e.Entity.OrderId,"Specifications");if(e.State!=EntityState.Added)Child((int)e.OriginalValues[nameof(FaildsOrder.OrderId)],"Specifications");}
            if(!orders.Any() && !childFields.Any())return asynchronous?await base.SaveChangesAsync(accept,token):base.SaveChanges(accept);
            using var transaction=Database.CurrentTransaction==null?(asynchronous?await Database.BeginTransactionAsync(token):Database.BeginTransaction()):null;
            var pending=new List<PendingOrder>();var history=new List<OrderHistory>();
            // When callers request deferred AcceptAllChanges, restore their pending entries after atomic history persistence.
            var deferred=!accept?ChangeTracker.Entries().Where(e=>e.State==EntityState.Added || e.State==EntityState.Modified || e.State==EntityState.Deleted).Select(e=>(Entry:e,State:e.State,Original:e.OriginalValues.Clone())).ToList():null;
            try
            {
                var ids=orders.Where(e=>e.State!=EntityState.Added).Select(e=>e.Entity.Id).Concat(childFields.Keys).Where(id=>id>0).Distinct().OrderBy(id=>id).ToList();
                foreach(var id in ids)
                {
                    if(asynchronous)await Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM dbo.Orders WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}",token);
                    else Database.ExecuteSqlInterpolated($"SELECT Id FROM dbo.Orders WITH (UPDLOCK,HOLDLOCK) WHERE Id={id}");
                }
                foreach(var entry in orders)
                {
                    var row=new PendingOrder{Order=entry.Entity,Entry=entry,State=entry.State};
                    if(entry.State!=EntityState.Added)
                    {
                        row.Before=asynchronous?await entry.GetDatabaseValuesAsync(token):entry.GetDatabaseValues();
                        if(entry.State==EntityState.Deleted && row.Before!=null)row.Order=(Orders)row.Before.ToObject();
                        if(row.Before!=null)foreach(var field in HistoryFields)if(!Equals(row.Before[field.Key],entry.CurrentValues[field.Key]))row.Fields.Add(field.Value);
                    }
                    if(childFields.TryGetValue(entry.Entity.Id,out var fields))row.Fields.UnionWith(fields);
                    pending.Add(row);
                }
                foreach(var child in childFields.Where(c=>!orders.Any(e=>e.Entity.Id==c.Key)))
                {
                    var order=asynchronous?await Orders.AsNoTracking().FirstOrDefaultAsync(o=>o.Id==child.Key,token):Orders.AsNoTracking().FirstOrDefault(o=>o.Id==child.Key);
                    if(order!=null)pending.Add(new PendingOrder{Order=order,State=EntityState.Unchanged,Fields=child.Value});
                }
                var count=asynchronous?await base.SaveChangesAsync(true,token):base.SaveChanges(true);
                var now=DateTime.UtcNow;
                foreach(var item in pending)
                {
                    var action="Updated";
                    if(item.State==EntityState.Added)action="Created";
                    else if(item.State==EntityState.Deleted)action="Deleted";
                    else if(item.State==EntityState.Unchanged)action="MediaUpdated";
                    else if(item.Fields.Count==0)continue;
                    else if(item.Before!=null)
                    {
                        var previousState=(bool)item.Before["State"];var previousIn=(DateTime)item.Before["DateIn"];var previousOut=(DateTime?)item.Before["DateOut"];
                        if(OrderHistoryOperation=="Republished" && item.Order.State)action="Republished";
                        else if(previousState && !item.Order.State)action="Paused";
                        else if(item.Order.State && (previousIn!=item.Order.DateIn || (previousOut<now.Date && previousOut!=item.Order.DateOut)))action="Republished";
                        else if(!previousState && item.Order.State)action="Published";
                    }
                    var order=item.Order;
                    OrderHistory Record(string kind)=>new OrderHistory{OriginalOrderId=order.Id,OrderId=kind=="Deleted"?(int?)null:order.Id,ClientId=order.ClientId,OwnerUserId=order.User_Id,
                        ActorUserId=OrderHistoryActorId,Action=kind,Source=OrderHistorySource??"System",OccurredOn=now,OrderTitle=order.Title??string.Empty,Price=order.Value,State=order.State,DateIn=order.DateIn,DateOut=order.DateOut,ChangedFields=item.Fields.Any()?string.Join(",",item.Fields.OrderBy(f=>f)):null};
                    history.Add(Record(action));
                    if(action=="Created" && order.State && order.DateIn<=now.Date && order.DateOut>=now.Date)history.Add(Record("Published"));
                }
                if(history.Any())
                {OrderHistories.AddRange(history);if(asynchronous)await base.SaveChangesAsync(true,token);else base.SaveChanges(true);}
                if(transaction!=null){if(asynchronous)await transaction.CommitAsync(token);else transaction.Commit();}
                if(deferred!=null)foreach(var entry in deferred){entry.Entry.State=entry.State;entry.Entry.OriginalValues.SetValues(entry.Original);}
                return count;
            }
            catch
            {foreach(var row in history)Entry(row).State=EntityState.Detached;throw;}
        }
    }
}
