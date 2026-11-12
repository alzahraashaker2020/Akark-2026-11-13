using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
   public class Orders
    {
        [DisplayName("#")]
        public int Id { get; set; }
        public int? ClientId { get; set; }
        public int? CreatedByUserId { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        [Required(ErrorMessage = " يجب ادخال عنوان الاعلان ")]
        [DisplayName("عنوان الاعلان")]
        public string Title { get; set; }

        [Required(ErrorMessage = " يجب ادخال وصف الاعلان ")]
        [DisplayName("وصف الاعلان")]
        public string Description { get; set; }

        [Required(ErrorMessage = " يجب ادخال تاريخ بداية الاعلان ")]
        public DateTime DateIn { get; set; }

        public DateTime? DateOut { get; set; }

        public bool State { get; set; }
        [ForeignKey("Areaes")]
        public int Area_Id { get; set; }
        [ForeignKey("TypeOfOrder")]
        public int Type_Id { get; set; }
        [ForeignKey("AppUsers")]
        public int User_Id { get; set; }
        [ForeignKey("ProductsOrServices")]
        public int Product_Id { get; set; }
        [Required(ErrorMessage = " يجب ادخال السعر ")]
        [DisplayName("السعر")]
        public double Value { get; set; }
        public double Latute { get; set; }
        public double Longute { get; set; }

        public virtual Areaes Areaes { set; get; }
        public virtual AppUsers AppUsers { get; set; }
        public virtual TypeOfOrder TypeOfOrder { set; get; }
        public virtual ICollection<OrderPromotion> OrderPromotions { get; set; }
        public virtual ICollection<ImageOrder> Image_Orders { get; set; }
        public virtual ICollection<FaildsOrder> FaildsOrders { get; set; }
        public virtual ProductsOrServices ProductsOrServices { set; get; }

        public virtual ICollection<UserRequest> UserRequests { get; set; }

    }
}
