using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
   public  class RolePrivilageRepository:RepositoryBase<RolePrivilage>,IRolePrivilageRepository
    {
        public RolePrivilageRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
