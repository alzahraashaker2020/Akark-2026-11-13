using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class RolePrivilage
    {
        public int ID { set; get; }

        [ForeignKey("Role")]
        public int RoleID { set; get; }
        [ForeignKey("Privialge")]

        public int PrivilageID { set; get; }
        public virtual Role Role { set; get; }
        public virtual Privialge Privialge { set; get; }
    }
}
