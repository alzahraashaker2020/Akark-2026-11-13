using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class SubscriptiontypeRepository:RepositoryBase<Subscriptiontype>,ISubscriptiontypeRepository
    {
        public SubscriptiontypeRepository(AswaknaContext context) : base(context)
        {
                
        }
    }
}
