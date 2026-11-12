using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class Requests
    {
        public Requests()
        {
            RequestDetails = new HashSet<RequestDetails>();
        }
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Desc { get; set; }
        public string Message { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy'-'MM'-'dd}", ApplyFormatInEditMode = true)]
        public DateTime? Date { get; set; }
        public string State { get; set; }
        

        public virtual AppUsers User { get; set; }
        public virtual ICollection<RequestDetails> RequestDetails { get; set; }
    }
}
