using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class Advertisment
    {
        public int ID { get; set; }
        public string  Header { get; set; }
        public string Description { get; set; }

        [Display(Name ="تاريخ العرض")]
        public DateTime PostedON { get; set; }
        [Display(Name ="تاريخ انتهاء العرض")]
        public DateTime RemovedON { get; set; }

        [ForeignKey("AdvCategory")]
        public int CategoryID { get; set;}


        public virtual ICollection<AdvImages> AdvImages { get; set; }
        public virtual AdvCategory AdvCategory{ get; set; }
    }
}
