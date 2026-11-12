
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class FeaturesClients
    {

        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب اختيار الخدمه او الميزة ")]
        public int? FeatureId { get; set; }

        [Required(ErrorMessage = " يجب اختيار التاجر ")]
        public int? ClientId { get; set; }

        [Required(ErrorMessage = " يجب اختيار مدة الخدمه او الميزة ")]
        [DisplayName("مدة الخدمه/الميزة")]
        public int? SubscrPeriod { get; set; }

        [Required(ErrorMessage = " يجب اختيار تاريخ الاشتراك ")]
        [DisplayFormat(DataFormatString = "{0:yyyy'/'MM'/'dd}", ApplyFormatInEditMode = true)]
        [DisplayName("تاريخ الاشتراك")]
        public DateTime? SubscrDate { get; set; }

        [DisplayName("تاريخ التجديد")]
        [DisplayFormat(DataFormatString = "{0:yyyy'/'MM'/'dd}", ApplyFormatInEditMode = true)]
        public DateTime? RenewDate { get; set; }

        [DisplayName(" قيمة الاشتراك")]
        public double? SubscrValue { get; set; }
        [DisplayName("الحالة")]
        public bool? Status { get; set; }

        public virtual Clients Client { get; set; }
        public virtual Features Feature { get; set; }
    }
}
