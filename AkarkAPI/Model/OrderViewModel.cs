using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AkarkAPI.Model
{
    public class OrderViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال عنوان الاعلان ")]
        [DisplayName("عنوان الاعلان")]
        public string Title { get; set; }
        [Required(ErrorMessage = " يجب ادخال وصف الاعلان ")]
        [DisplayName("وصف الاعلان")]
        public string Description { get; set; }
        [Required(ErrorMessage = " يجب ادخال تاريخ بداية الاعلان ")]
        [DisplayName("تاريخ بداية عرض الاعلان")]
        public DateTime DateIn { get; set; }
        [DisplayName("تاريخ نهاية عرض الاعلان")]
        public DateTime? DateOut { get; set; }
        [DisplayName("حالة الاعلان")]
        public bool State { get; set; }
        [Required(ErrorMessage = " يجب اختيار المنطقة ")]
        [DisplayName("المنطقة")]
        public int Area_Id { get; set; }
        [Required(ErrorMessage = " يجب اختيار الدولة ")]
        [DisplayName("الدولة")]
        public int Country_Id { get; set; }
        [Required(ErrorMessage = " يجب اختيار المدينة  ")]
        [DisplayName("المدينة")]
        public int city_Id { get; set; }
        [Required(ErrorMessage = " يجب اختيار المحافظة ")]
        [DisplayName("المحافظة")]
        public int Gover_Id { get; set; }
        [Required(ErrorMessage = " يجب اختيار النوع ")]
        [DisplayName("النوع")]
        public int Type_Id { get; set; }

        [DisplayName("المستخدم")]
        public int User_Id { get; set; }

        [DisplayName("المستخدم")]
        public string User_Name { get; set; }
        [Required(ErrorMessage = " يجب اختيار الفئة  ")]
        [DisplayName("الفئة")]
        public int Product_Id { get; set; }
        [DisplayName("المجموعة")]
        public int Category_Id { get; set; }
        [DisplayName("المجموعة")]
        public string Category_Name { get; set; }
        [DisplayName("المنطقة")]
        public string Area_name { get; set; }
        [DisplayName("الدولة")]
        public string Country_name { get; set; }
        [DisplayName("المدينة")]
        public string city_name { get; set; }
        [DisplayName("المحافظة")]
        public string Gover_name { get; set; }
        [DisplayName("النوع")]
        public string Type_name { get; set; }


        [DisplayName("الفئة")]
        public string Product_name { get; set; }
        [Required(ErrorMessage = " يجب ادخال السعر ")]
        [DisplayName("السعر")]
        public double Value { get; set; }
        public string UrlImag { get; set; }
        [DisplayName(" احداثيات الموقع")]
        public double  lat { get; set; }
        [DisplayName(" احداثيات الموقع ")]
        public double longu { get; set; }

        public double? minPrice { get; set; }
        public double? maxPrice { get; set; }
        public List<int> productFieldIds { get; set; }
        public List <string> FieldValues { get; set; }

        public List<FaildsOrderViewModel> faildsOrder { get; set; }
        public List<ImageOrderViewModel> imageOrders { get; set; }
    }
}
