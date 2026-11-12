using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class RequestsRepository:RepositoryBase<Requests>,IRequestsRepository
    {
        public RequestsRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
