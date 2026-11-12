using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AswaqnaDAL.Models
{
    public partial class Industries
    {
        public Industries()
        {
            Categories = new HashSet<Categories>();
            Clients = new HashSet<Clients>();
            IndustryCategories = new HashSet<IndustryCategories>();
        }

        [DisplayName("#")]
        public int Id { get; set; }

        [Required(ErrorMessage = "يجب ادخال الاسم ")]
        [DisplayName("مجال الصناعة")]
        public string Name { get; set; }

        [Required(ErrorMessage = "يجب ادخال الوصف ")]
        [DisplayName("الوصف")]
        public string Desc{ get; set; }

        public virtual ICollection<Categories> Categories { get; set; }
        public virtual ICollection<Clients> Clients { get; set; }
        public virtual ICollection<IndustryCategories> IndustryCategories { get; set; }
    }
}
