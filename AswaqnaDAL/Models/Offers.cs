using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.Models
{
    public partial class Offers
    {
        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب اختيار المنتج ")]
        [DisplayName("المنتج ")]
        public int? ProdOrServId { get; set; }

        [DisplayName("التاجر ")]
        public int? ClientId { get; set; }

        [DisplayName("صوره  العرض ")]
        public string Image { get; set; }

        [Required(ErrorMessage = " يجب ادخال الوصف ")]
        [DisplayName("الوصف")]
        public string Desc { get; set; }

        [DisplayName("عدد ايام العرض")]
        [RegularExpression(@"^(?:[1-9]\d*)?(?:\.\d+)?$", ErrorMessage = "يجب ادخال قيمه صحيحة")]
        public int? NumDays { get; set; }

        [Required(ErrorMessage = " يجب ادخال تاريخ العرض ")]
        [DisplayName("تاريخ العرض")]
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        public DateTime? DisplayDate { get; set; }

        public virtual Clients Client { get; set; }
        public virtual ProductsOrServices ProdOrServ { get; set; }

    }
}
