using System;
namespace AswaqnaDAL.Models
{
    public class UserRequestEvent
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int? ActorId { get; set; }
        public string EventType { get; set; }
        public DateTime OccurredOn { get; set; }
        public virtual UserRequest Request { get; set; }
        public virtual AppUsers Actor { get; set; }
    }
}
