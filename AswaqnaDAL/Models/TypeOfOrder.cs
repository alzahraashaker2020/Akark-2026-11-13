using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.Models
{
  public  class TypeOfOrder
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال النوع ")]
        [DisplayName("الاسم ")]
        public string Name { get; set; }

        public virtual ICollection<Orders> Orders { get; set; }
    }
}
