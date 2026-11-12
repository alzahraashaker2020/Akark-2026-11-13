using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
   public class CityViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المدينة ")]
        [DisplayName("اسم المدينة")]
        public string Name { get; set; }

        [DisplayName("اسم المحافظة")]
        public string Governmentname { set; get; }
        [Required(ErrorMessage = " يجب اختيار المحافظة  ")]
        [DisplayName("اسم المحافظة")]
        public int GovernmentId { get; set; }
    }
}
