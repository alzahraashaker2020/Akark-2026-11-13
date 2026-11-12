using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class Fields
    {
        public Fields()
        {
            ProductFields = new HashSet<ProductFields>();
        }

        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب ادخال اسم الحقل ")]
        [DisplayName("اسم الحقل")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب ادخال وصف الحقل ")]
        [DisplayName("وصف الحقل")]
        public string Caption { get; set; }

        [Required(ErrorMessage = " يجب ادخال نوع البيانات ")]
        [DisplayName("نوع البيانات")]
        public string Type { get; set; }

        [Required(ErrorMessage = " يجب ادخال أداة الاضافة ")]
        [DisplayName("أداة الاضافة")]
        public string ToolAdd { get; set; }

        [Required(ErrorMessage = " يجب ادخال أداة التعديل ")]
        [DisplayName("أداة التعديل")]
        public string ToolEdit { get; set; }

        [Required(ErrorMessage = " يجب ادخال أداة العرض ")]
        [DisplayName("أداة العرض")]
        public string ToolView { get; set; }

        [DisplayName("أقصى طول")]
        [RegularExpression(@"^(?:[1-9]\d*|0)?(?:\.\d+)?$", ErrorMessage = "يجب ادخال رقم صحيح  (مثال: xx.xx)")]
        public int? MaxLength { get; set; }

        [DisplayName(" اقل قيمة")]
        [RegularExpression(@"^(?:[1-9]\d*|0)?(?:\.\d+)?$", ErrorMessage = "يجب ادخال قيمه صحيحة")]
        public int? MinValue { get; set; }

        [DisplayName(" اكبر قيمة")]
        [RegularExpression(@"^(?:[1-9]\d*|0)?(?:\.\d+)?$", ErrorMessage = "يجب ادخال قيمه صحيحة")]
        public double? MaxValue { get; set; }

        [Required(ErrorMessage = " يجب ادخال حالة الحقل ")]
        [DisplayName("حالة الحقل")]
        public bool? State { get; set; }

        public virtual ICollection<ProductFields> ProductFields { get; set; }
    }
}
