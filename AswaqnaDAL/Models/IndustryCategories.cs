using System;
using System.Collections.Generic;

namespace AswaqnaDAL.Models
{
    public partial class IndustryCategories
    {
        public int Id { get; set; }
        public int IndustryId { get; set; }
        public int? CategoryId { get; set; }
        public bool? State { get; set; }
        public string Desc { get; set; }

        public virtual Categories Category { get; set; }
        public virtual Industries Industry { get; set; }
    }
}
