using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AswaqnaDAL.ViewModels
{
    public class ImageOrderViewModel
    {

        public int Id { get; set; }
        public string Url { get; set; }
        public bool Primery { get; set; }
        public int ImageOrderId { get; set; }
    }
}
