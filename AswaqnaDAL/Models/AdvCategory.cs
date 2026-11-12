using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class AdvCategory
    {

        public int ID { get; set; }

        public string type { get; set; }


        public virtual ICollection<Advertisment> Advertisments { get; set; }

    }
}
