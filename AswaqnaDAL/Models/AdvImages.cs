using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class AdvImages
    {
        public int ID { get; set; }

        public string Image { get; set; }

        [ForeignKey("Advertisment")]
        public int AdvertismentID { get; set; }


        public virtual Advertisment Advertisment { get; set; }





    }
}
