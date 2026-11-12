using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using APIServices.IRepositories;


namespace APIServices.Repositories
{
    public class AppUserRepository : RepositoryBase<AppUsers>, IAppUserRepository
    {
        public AppUserRepository( AswaknaContext context) : base(context)
        {

        }
    }
}
