using System;
using System.Collections.Generic;

namespace AswaqnaDAL.Models
{
    public partial class Role
    {
        public Role()
        {
            Users = new HashSet<AppUsers>();
            RolePrivilage = new HashSet<RolePrivilage>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<AppUsers> Users { get; set; }
        public virtual ICollection<RolePrivilage> RolePrivilage { get; set; }

    }
}
