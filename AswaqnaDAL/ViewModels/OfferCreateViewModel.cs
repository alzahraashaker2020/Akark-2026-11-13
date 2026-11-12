using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
    public class OfferCreateViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = " يجب اختيار المنتج ")]
        public int? ProdOrServId { get; set; }
        public int? ClientId { get; set; }

        [DisplayName("صوره  العرض ")]
        public IFormFile Photo { get; set; }

        [Required(ErrorMessage = " يجب ادخال الوصف ")]
        [DisplayName("الوصف")]
        public string Desc { get; set; }

        [Required(ErrorMessage = " يجب ادخال تاريخ العرض ")]
        [DisplayName("تاريخ العرض")]
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        public DateTime? DisplayDate { get; set; }

        public virtual Clients Client { get; set; }
        public virtual ProductsOrServices ProdOrServ { get; set; }
    }
}
