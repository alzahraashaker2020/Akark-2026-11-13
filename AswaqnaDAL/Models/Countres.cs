using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class Countres
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم الدولة ")]
        [DisplayName("اسم الدولة")]
        public string Name { get; set; }

        public virtual ICollection<Governorates> Governorates { get; set; }
    }
}
