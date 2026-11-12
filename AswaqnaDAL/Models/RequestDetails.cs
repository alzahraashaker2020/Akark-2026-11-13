using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class RequestDetails
    {
        public RequestDetails()
        {
            ReceiverSign = false;
        }

        public int Id { get; set; }
        public int ProdOrServId { get; set; }
        public int? ClientId { get; set; }
        public double? Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
        public string Desc { get; set; }
        [StringLength(50)]
        public string State { get; set; }
        public int? RequestId { get; set; }
        public bool ReceiverSign { set; get; }
        public virtual Clients Client { get; set; }
        public virtual ProductsOrServices ProdOrServ { get; set; }
        public virtual Requests Request { get; set; }

    }
}
