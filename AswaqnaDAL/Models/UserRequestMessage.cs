using System;
namespace AswaqnaDAL.Models
{
    public class UserRequestMessage
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public int? SenderId { get; set; }
        public bool FromClient { get; set; }
        public string Body { get; set; }
        public DateTime SentOn { get; set; }
        public DateTime? ReadOn { get; set; }
        public string OperationKey { get; set; }
        public virtual UserRequest Request { get; set; }
        public virtual AppUsers Sender { get; set; }
    }
}
