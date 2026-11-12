using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class ProductFields
    {
        public ProductFields()
        {
            ProductData = new HashSet<ProductData>();
        }

        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب اختيار المنتج او الخدمة ")]
        [DisplayName("المنتج او الخدمة")]
        public int? ProdOrServId { get; set; }

        [Required(ErrorMessage = " يجب اختيار الحقل ")]
        [DisplayName("الحقل")]
        public int? FieldId { get; set; }

        public virtual Fields Field { get; set; }
        public virtual ProductsOrServices ProdOrServ { get; set; }
        public virtual ICollection<ProductData> ProductData { get; set; }
        public virtual ICollection<FaildsOrder> FaildsOrders { get; set; }
    }
}
