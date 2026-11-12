using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class ProductsOrServices
    {
        public ProductsOrServices()
        {
            Offers = new HashSet<Offers>();
            ProductData = new HashSet<ProductData>();
            ProductFields = new HashSet<ProductFields>();
            RequestDetails = new HashSet<RequestDetails>();
            Ratings = new HashSet<Rating>();

        }

        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب ادخال الاسم ")]
        [DisplayName(" المنتج او الخدمة")]
        public string Name { get; set; }

        //[Required(ErrorMessage = " يجب ادخال الكود ")]
        //[DisplayName("الكود")]
        //public string Code { get; set; }

        [Required(ErrorMessage = " يجب اختيار الفئة ")]
        public int? CategoryId { get; set; }

        [DisplayName("صوره المنتج او الخدمة")]
        public string Image { get; set; }
        public int? ImgByte { get; set; }

        [Required(ErrorMessage = " يجب اختيار الحاله ")]
        [DisplayName("الحالة")]
        public bool? State { get; set; }

        [Required(ErrorMessage = " يجب ادخال الوصف ")]
        [DisplayName("الوصف")]
        public string Desc { get; set; }

        public virtual Categories Category { get; set; }
        public virtual ICollection<Offers> Offers { get; set; }
        public virtual ICollection<ProductData> ProductData { get; set; }
        public virtual ICollection<ProductFields> ProductFields { get; set; }
        public virtual ICollection<RequestDetails> RequestDetails { get; set; }
        public virtual ICollection<Rating> Ratings { set; get; }
        public virtual ICollection<Orders> Orders { set; get; }

    }
}
