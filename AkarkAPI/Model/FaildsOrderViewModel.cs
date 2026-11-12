using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AkarkAPI.Model
{
    public class FaildsOrderViewModel 
    {
        public int Id { get; set; }
     
        public int IdFailds { get; set; }

        public string NameFailds { get; set; }
        public string QtyFailds { get; set; }
       
        public int OrderId { get; set; }
    }
}
