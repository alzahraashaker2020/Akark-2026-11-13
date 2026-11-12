using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
  public   class HomeViewModel
    {
        public IEnumerable<OrderViewModel> OrderList { get; set; }
        public int Country_Id { get; set; }
        public int Gover_Id { get; set; }
        public int city_Id { get; set; }
        public int Area_Id { get; set; }
        public int Type_Id { get; set; }
        public int Category_Id { get; set; }
        public int Product_Id { get; set; }


    }
}
