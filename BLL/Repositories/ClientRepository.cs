using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class ClientRepository : RepositoryBase<Clients>, IClientRepository
    {
        public ClientRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
