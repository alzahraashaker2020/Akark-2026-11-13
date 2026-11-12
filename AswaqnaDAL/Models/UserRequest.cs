using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class UserRequest
    {
        [Key]
        public int RequestId { get; set; }

        [ForeignKey("user")]
        public int? UserId { get; set; }

        [ForeignKey("Client")]
        public int ClientId { get; set; }

        [ForeignKey("Order")]
        public int? OrderId { get; set; }
        public int? OriginalOrderId { get; set; }

        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public DateTime? ContactConsentOn { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string GuestAccessHash { get; set; }
        public bool ShouldSerializeGuestAccessHash() => false;
        public bool IsInterest { get; set; }
        public int? InterestType { get; set; } // 1 rent, 2 buy; server snapshot of listing type.
        public string OrderTitle { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? UserReadOn { get; set; }
        public DateTime? ClientReadOn { get; set; }
        [Timestamp] public byte[] RowVersion { get; set; }
        public virtual ICollection<UserRequestMessage> Messages { get; set; }
        public virtual ICollection<UserRequestEvent> Events { get; set; }

        [Display(Name = "الرسالة")]
        public string Message { get; set; }

        [Display(Name = "تاريخ الارسال")]
        public DateTime SendedOn { get; set; }


        [Display(Name = "رد التاجر")]
        public string ClientReply { get; set; }

        [Display(Name = "تاريخ الرد")]
        public DateTime ReplayedON { get; set; }


        public int State { get; set; } //UnderExecution,accepted,Rejected


        public virtual AppUsers user { get; set;}
        public virtual Clients Client { get; set;}
        public virtual Orders Order{ get; set;}




    }
}
