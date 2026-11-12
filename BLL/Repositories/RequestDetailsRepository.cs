using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
  public   class RequestDetailsRepository:RepositoryBase<RequestDetails>,IrequestDetailsRepository
    {
        public RequestDetailsRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
