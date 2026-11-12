using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
  public   class RoleRepository:RepositoryBase<Role>,IRoleRepository
    {
        public RoleRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
