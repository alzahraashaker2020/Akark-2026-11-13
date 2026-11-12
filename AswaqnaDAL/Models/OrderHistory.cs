using System;
namespace AswaqnaDAL.Models
{
    public class OrderHistory
    {
        public int Id { get; set; }
        public int OriginalOrderId { get; set; }
        public int? OrderId { get; set; }
        public int? ClientId { get; set; }
        public int OwnerUserId { get; set; }
        public int? ActorUserId { get; set; }
        public string Action { get; set; }
        public string Source { get; set; }
        public DateTime OccurredOn { get; set; }
        public string OrderTitle { get; set; }
        public double Price { get; set; }
        public bool State { get; set; }
        public DateTime DateIn { get; set; }
        public DateTime? DateOut { get; set; }
        public string ChangedFields { get; set; }
        public virtual Orders Order { get; set; }
        public virtual Clients Client { get; set; }
        public virtual AppUsers OwnerUser { get; set; }
        public virtual AppUsers ActorUser { get; set; }
    }
}
