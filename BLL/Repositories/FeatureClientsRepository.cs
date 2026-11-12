using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class FeatureClientsRepository : RepositoryBase<FeaturesClients>,IFeatureClientsRepository
    {
         public FeatureClientsRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
