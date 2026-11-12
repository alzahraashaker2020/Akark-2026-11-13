using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AswaqnaDAL.ViewModels
{
   public class UserRequestInTotalViewModel
    {
        public UserRequestInTotalViewModel()
        {
            RequestDetails = new HashSet<RequestDetails>();
        }
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Desc { get; set; }
        [DisplayName("تاريخ الطلب")]
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        public DateTime? Date { get; set; }
        [DisplayName("تاريخ الطلب")]
        public string State { get; set; }
        [DisplayName("اجمالى  الطلب")]
        public decimal Total { get; set; }


        public virtual AppUsers User { get; set; }
        public virtual ICollection<RequestDetails> RequestDetails { get; set; }
    }
}
