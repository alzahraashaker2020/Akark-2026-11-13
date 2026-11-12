using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class IndustriesRepository : RepositoryBase<Industries>,IIndustriesRepository
    {
        public IndustriesRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
