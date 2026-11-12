using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
    public class Areaes
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المنطقة ")]
        [DisplayName("اسم المنطقة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب اختيار المدينة  ")]
        [DisplayName("اسم المنطقة")]
        [ForeignKey("Cites")]
        public int CityId { get; set; }
        public virtual Cites City { set; get; }
        public virtual ICollection<Orders> Orders { get; set; }
    }
}
