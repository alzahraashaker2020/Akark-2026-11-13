using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
    public class ProductOrServiceCreateViewModel
    {
        public ProductOrServiceCreateViewModel()
        {
            ProductData = new HashSet<ProductData>();
            ProductFields = new HashSet<ProductFields>();
            RequestDetails = new HashSet<RequestDetails>();
        }

        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال الاسم ")]
        [DisplayName(" المنتج او الخدمة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب ادخال الكود ")]
        [DisplayName("الكود")]
        public string Code { get; set; }

        [Required(ErrorMessage = " يجب اختيار الفئة ")]
        public int? CategoryId { get; set; }

        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image { get; set; }
        public int? ImgByte { get; set; }

        [Required(ErrorMessage = " يجب اختيار الحاله ")]
        [DisplayName("الحالة")]
        public bool? State { get; set; }

        [Required(ErrorMessage = " يجب ادخال الوصف ")]
        [DisplayName("الوصف")]
        public string Desc { get; set; }
        public virtual Categories Category { get; set; }
        public virtual ICollection<ProductData> ProductData { get; set; }
        public virtual ICollection<ProductFields> ProductFields { get; set; }
        public virtual ICollection<RequestDetails> RequestDetails { get; set; }


    }
}
