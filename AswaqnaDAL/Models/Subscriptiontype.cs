using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AswaqnaDAL.Models
{
  public  class Subscriptiontype
    {
        [DisplayName("#")]
        public int Id { get; set; }
        
        [Required(ErrorMessage = " يجب ادخال حالة الاشتراك ")]
        [DisplayName("حالة الاشتراك")]
        
        public string Name { get; set; }
        
        [ForeignKey("Subscription")]
        public int SubscriptionId { get; set; }
        
        public virtual Subscription Subscription { set; get; }
        public virtual ICollection<FetureSubscription> FetureSubscriptions { set; get; }
    }
}
