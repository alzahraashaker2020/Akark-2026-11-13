using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class Privialge
    {
        public Privialge()
        {
            RolePrivilage = new HashSet<RolePrivilage>();

        }
        public int ID { set; get; }
        public string Title { set; get; }
        public virtual ICollection<RolePrivilage> RolePrivilage { get; set; }

    }
}
