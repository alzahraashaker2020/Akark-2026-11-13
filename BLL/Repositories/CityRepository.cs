using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
  public  class CityRepository : RepositoryBase<Cites>,ICityRepository
    {
        public CityRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
