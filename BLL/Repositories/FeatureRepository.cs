using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class FeatureRepository : RepositoryBase<Features>,IFeatureRepository
    {
        public FeatureRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
