using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
    public class OrderViewModel
    {
        [DisplayName("#")]
        public int Id { get; set; }
        public int? ClientId { get; set; }
        public bool IsFeatured { get; set; }
        public string MerchantTypeName { get; set; }
        public string MerchantTypeNameEn { get; set; }
        public bool IsVerifiedAccount {get;set;}
        public bool IsSponsored {get;set;}
        public long ListingViews {get;set;}
        public string AdvertiserImage {get;set;}
        public string AdvertiserPhone { get; set; }
        public int? SavedOrderId { get; set; }
        public int PhotoCount { get; set; }
        public string PropertyArea { get; set; }
        public string Bedrooms { get; set; }
        public string Bathrooms { get; set; }
        public DateTime? FeaturedUntil { get; set; }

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

        [Required(ErrorMessage = " يجب اختيار المجموعه  ")]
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

        //[Required(ErrorMessage = " يجب اضافة الصورة الرئيسية ")]
        [DisplayName(" الصورة الرئيسية  ")]

        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
        public List<int> RemoveImageIds { get; set; } = new List<int>();
        public  IFormFile  Image1 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image2 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image3 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image4 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image5 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image6 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image7 { get; set; }
        [DisplayName("صوره النتج او الخدمة")]
        public IFormFile Image8 { get; set; }
        [DisplayName(" الصورة الرئيسية : صوره النتج او الخدمة ")]
        public string UrlImag { get; set; }
        [DisplayName(" احداثيات الموقع")]
        public double  lat { get; set; }
        [DisplayName(" احداثيات الموقع ")]
        public double longu { get; set; }

        public double? minPrice { get; set; }
        public double? maxPrice { get; set; }
        public List<int> productFieldIds { get; set; }
        public List <string> FieldValues { get; set; }
    }
}
