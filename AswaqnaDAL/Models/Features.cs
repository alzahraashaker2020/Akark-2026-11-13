using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class Features
    {
        public Features()
        {
            FeaturesClients = new HashSet<FeaturesClients>();
        }

        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب ادخال اسم الميزة ")]
        [DisplayName("اسم الميزة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب اختيار نوع الاشتراك  ")]
        [DisplayName("نوع الاشتراك فى الميزة")]
        public string SubscrType { get; set; }

        [Required(ErrorMessage = " يجب ادخال سعر الاشتراك  ")]
        [DisplayName("سعر الاشتراك")]
        [RegularExpression(@"^(?:[1-9]\d*|0)?(?:\.\d+)?$", ErrorMessage ="يجب ادخال قيمه صحيحة")]
        public double? SubscrPrice { get; set; }
        public virtual ICollection<FeaturesClients> FeaturesClients { get; set; }
    }
}
