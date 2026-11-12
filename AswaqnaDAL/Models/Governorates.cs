using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class Governorates
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المحافظة ")]
        [DisplayName("اسم المحافظة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب اختيار الدولة  ")]
        [DisplayName("اسم الدولة")]

        [ForeignKey("Countres")]

        public int  CountryID { set; get; }
        public virtual Countres Country { set; get; }
        public virtual ICollection<Cites> City { get; set; }

    }
}
