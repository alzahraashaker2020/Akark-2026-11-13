using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
   public class SubscriptiontypeViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال حالة الاشتراك ")]
        [DisplayName("حالة الاشتراك")]
        public string Name { get; set; }

        [DisplayName("نوع الاشتراك")]
        public string Subscriptionname { set; get; }
        [Required(ErrorMessage = " يجب اختيار نوع الاشتراك  ")]
        [DisplayName("نوع الاشتراك")]
        public int SubscriptionId { get; set; }
    }
}
