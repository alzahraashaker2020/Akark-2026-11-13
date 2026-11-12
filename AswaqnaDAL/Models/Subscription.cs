using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.Models
{
  public  class Subscription
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال نوع الحساب ")]
        [DisplayName("نوع الحساب")]
        public string Name { get; set; }

        public virtual ICollection<Subscriptiontype> Subscriptiontypes { get; set; }
    }
}
