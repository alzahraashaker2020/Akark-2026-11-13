using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
   public class GovernmentViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المحافظة ")]
        [DisplayName("اسم المحافظة")]
        public string Name { get; set; }

        [DisplayName("اسم الدولة")]
        public string Countryname { set; get; }
        [Required(ErrorMessage = " يجب اختيار الدولة  ")]
        [DisplayName("اسم الدولة")]
        public int CountryId { get; set; }
    }
}
