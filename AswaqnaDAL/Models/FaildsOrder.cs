using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class FaildsOrder
    {


        public int Id { get; set; }
        [ForeignKey("ProductFields")]
        public int IdFailds { get; set; }
        public string QtyFailds { get; set; }
        [ForeignKey("Orders")]
        public int OrderId { get; set; }
        public virtual Orders Orders { set; get; }

        public virtual ProductFields ProductFields { get; set; }


    }
}
