using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class ImageOrder
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب اختيار الصورة ")]
        [DisplayName("اسم الصورة")]
        public string Url { get; set; }

        [Required(ErrorMessage = " يجب اختيار حالة الصورة ")]
        [DisplayName("حالة الصورة")]
        public bool Primery { get; set; }
        [Required(ErrorMessage = " يجب اختيار الطلب ")]
        [DisplayName("رقم الطلب")]
        [ForeignKey("Orders")]
        public int ImageOrderId { get; set; }
        public virtual Orders Orders { set; get; }
    }
}
