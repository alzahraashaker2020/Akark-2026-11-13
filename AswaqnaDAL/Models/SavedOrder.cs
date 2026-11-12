using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class SavedOrder
    {
        public int ID { get; set; }

        [ForeignKey("user")]
        public int UserId { get; set; }
        
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        public DateTime savedon { get; set; }

        [ForeignKey("Client")]
        public int clientId { get; set; }

        public bool IsSaved { get; set; }

        public virtual AppUsers user { get; set; }
        public virtual Orders Order { get; set; }
        public virtual Clients Client { get; set; }



    }
}
