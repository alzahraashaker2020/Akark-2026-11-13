using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
  public   class OffersRepository : RepositoryBase<Offers>,IOffersRepository
    {
        public OffersRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
