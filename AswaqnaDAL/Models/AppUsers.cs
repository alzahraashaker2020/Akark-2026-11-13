using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AswaqnaDAL.Models
{
    public partial class AppUsers
    {
        public AppUsers()
        {
            Clients = new HashSet<Clients>();
            Requests = new HashSet<Requests>();
            State = false;
            Maintenances = new HashSet<Maintenance>();

        }
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [DisplayName("#")]
        public int Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال اسم المستخدم ")]
        [DisplayName("اسم المستخدم")]
        public string UserName { get; set; }

        [DisplayName("الاسم بالبطاقة")]
        public string RealName { get; set; }

        [Required(ErrorMessage = " يجب ادخال البريد الالكترونى ")]
        [DisplayName("البريد الالكترونى")]
        [RegularExpression(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}", ErrorMessage = "يجب ادخال بريد الكترونى صحيح")]
        public string Email { get; set; }

        [Required(ErrorMessage = " يجب ادخال الموبيل ")]
        [DisplayName("الموبيل")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^[0][1-9]\d{9}$|^[1-9]\d{9}$", ErrorMessage = "يجب ادخال رقم موبيل صحيح")]
        public string Phone { get; set; }

        [DisplayName("العنوان")]
        public string Address { get; set; }

        [Required(ErrorMessage = " يجب ادخال كلمة السر ")]
        [DisplayName("كلمة السر")]
        [DataType(DataType.Password)]
        [System.Text.Json.Serialization.JsonIgnore]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string Password { get; set; }
        public bool ShouldSerializePassword() => false;

        [System.Text.Json.Serialization.JsonIgnore]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string ConfirmPassword { get; set; }
        public bool ShouldSerializeConfirmPassword() => false;
        [System.Text.Json.Serialization.JsonIgnore]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
        public bool ShouldSerializeSecurityStamp() => false;

        [System.Text.Json.Serialization.JsonIgnore]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string PasswordHash { get; set; }
        public bool ShouldSerializePasswordHash() { return false; }

        [DisplayName(" الصورة")]
        public string Image { get; set; }
        public byte[] ImgByte { get; set; }
        [DisplayName("الحالة ")]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public bool? State { get; set; }
        public string Note { get; set; }
        [System.Text.Json.Serialization.JsonIgnore, Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string NormalizedPhone { get; set; }
        public bool ShouldSerializeNormalizedPhone()=>false;
        [System.Text.Json.Serialization.JsonIgnore, Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string PhoneLoginKey { get; set; }
        public bool ShouldSerializePhoneLoginKey()=>false;
        [System.Text.Json.Serialization.JsonIgnore, Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public bool IsPrimaryAdmin { get; set; }
        public bool ShouldSerializeIsPrimaryAdmin()=>false;
        [System.Text.Json.Serialization.JsonIgnore, Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string AdminPermissions { get; set; }
        public bool ShouldSerializeAdminPermissions()=>false;
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public int? RoleId { get; set; }

        [DisplayName("تاريخ التسجيل")]
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        public DateTime? SubscrDate { get; set; }
       
        //[ForeignKey("FetureSubscription")]
        //public int Id_FetureSubscription { get; set; }
        
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public virtual Role Role { get; set; }
        //public virtual FetureSubscription FetureSubscription { get; set; }
        public virtual ICollection<Clients> Clients { get; set; }
        public virtual ICollection<Orders> Orders { get; set; }
        public virtual ICollection<Requests> Requests { get; set; }
        public virtual ICollection<Maintenance> Maintenances { set; get; }

        public virtual ICollection<UserRequest> UserRequests { get; set; }

        public virtual ICollection<SavedOrder> SavedOrders { get; set; }

    }
}
