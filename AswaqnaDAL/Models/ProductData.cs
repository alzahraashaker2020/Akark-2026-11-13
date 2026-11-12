using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class ProductData
    {
        public ProductData()
        {
            Maintenances = new HashSet<Maintenance>();

        }
        [DisplayName("#")]
        public int Id { get; set; }
        [DisplayName("المنتج")]
        public int? ProdOrServId { get; set; }
        public int? ClientId { get; set; }
        public int? ProductFieldId { get; set; }
        //public double? Value { get; set; }
        //[DisplayName("تاريخ اضافة المنتج")]
        //[DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        //public DateTime? Date { get; set; }
        //[DisplayName("الحالة")]
        //public bool? State { get; set; }
        public int Id_Order { get; set; }
        public virtual Clients Client { get; set; }
        public virtual ProductsOrServices ProdOrServ { get; set; }
        public virtual ProductFields ProductField { get; set; }
        public virtual ICollection<Maintenance> Maintenances { set; get; }
        public virtual Orders Orders { get; set; }

    }
}
