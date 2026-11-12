using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
  public   class OrderViewModelToApi : OrderViewModel
    {
        public List<FaildsOrderViewModel> faildsOrder { get; set; }
        public List<ImageOrderViewModel> imageOrders { get; set; }
    }
}
