using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class Maintenance
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { set; get; }
        [ForeignKey("ProductData")]
        public int ProductDataID{ set; get; }
        [ForeignKey("Clients")]
        public int DealerID{set;get;}
        public string Image { set; get; }
        public string Desc { set; get; }
        public DateTime Date { set; get; }
        [ForeignKey("Users")]
        public int UserID { set; get; }

        public virtual Clients Clients { set; get; }
        public virtual ProductData ProductData { set; get; }
        public virtual AppUsers Users { set; get; }

    }
}

