using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
   public class RatingViewModel
    {
        public int ID { set; get; }
        
        public int ProductOrServeID { set; get; }
      
        public int ClientID { set; get; }
        public Int64 Bad { set; get; }
        public Int64 Pass { set; get; }
        public Int64 Good { set; get; }
        public Int64 VGood { set; get; }
        public Int64 Excellent { set; get; }
    }
}
