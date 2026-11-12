using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class Cites
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المدينة ")]
        [DisplayName("اسم المدينة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب اختيار المحافظة  ")]
        [DisplayName("اسم المحافظة")]
       [ ForeignKey("Governorates")]
        public int GovernmentId { get; set; }
        public virtual Governorates Governorates { set; get; }
        public virtual ICollection<Areaes> Areaes { get; set; }

    }
}
