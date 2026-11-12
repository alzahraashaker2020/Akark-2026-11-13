using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class Rating
    {

        //public Rating()
        //{
        //    Bad = 0;
        //    Good = 0;
        //    VGood = 0;
        //    Excellent = 0;
        //}
        public int ID { set; get; }

        [ForeignKey("ProductsOrServices")]
        public int ProductOrServeID { set; get; }
        
        [ForeignKey("Clients")]
        public int ClientID { set; get; }


        [ForeignKey("AppUsers")]
        public  int UserID { get; set; }
        public int Rate { get; set; }
        //public Int64 Bad { set; get; }
        //public Int64 Pass { set; get; }
        //public Int64 Good { set; get; }
        //public Int64 VGood { set; get; }
        //public Int64 Excellent { set; get; }
        public virtual ProductsOrServices ProductsOrServices { set; get; }
        public virtual Clients Clients { set; get; }
        public virtual AppUsers AppUsers { set; get; }

    }
}
