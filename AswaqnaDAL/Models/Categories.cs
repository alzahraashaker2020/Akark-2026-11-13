using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class Categories
    {
        public Categories()
        {
            IndustryCategories = new HashSet<IndustryCategories>();
            ProductsOrServices = new HashSet<ProductsOrServices>();
        }

        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب ادخال الاسم ")]
        [DisplayName("الفئة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب اختيار مجال الصناعه ")]
        [DisplayName("مجال الصناعه")]
        public int IndustryId { get; set; }

        [DisplayName("صوره الفئه")]
        public string Image { get; set; }

        [Required(ErrorMessage = " يجب اختيار حالة الفئه ")]
        [DisplayName("الحاله")]
        public bool? State { get; set; }

        [Required(ErrorMessage = " يجب ادخال الوصف ")]
        [DisplayName("الوصف")]
        public string Desc { get; set; }

        public virtual Industries Industry { get; set; }
        public virtual ICollection<IndustryCategories> IndustryCategories { get; set; }
        public virtual ICollection<ProductsOrServices> ProductsOrServices { get; set; }
    }
}
