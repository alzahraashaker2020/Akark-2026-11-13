using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
   public class MaintainanceViewModel
    {
        public int ProductDataID { set; get; }
        public int DealerID { set; get; }
        public string Desc { set; get; }
        public DateTime Date { set; get; }
        public int UserID { set; get; }
        public List<IFormFile> Images { get; set; }
        public List<ProductData> productDatalst { set; get; }
        public List<Clients> clientslst { set; get; }
    }
}
