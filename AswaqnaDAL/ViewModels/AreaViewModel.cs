using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
    public class AreaViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المنطقة ")]
        [DisplayName("اسم المنطقة")]
        public string Name { get; set; }

        [Required(ErrorMessage = " يجب اختيار المدينة  ")]
        [DisplayName("اسم المدينة")]
        
        public int CityId { get; set; }
        [DisplayName("اسم المدينة")]
        public string Cityname { get; set; }
    }
}
