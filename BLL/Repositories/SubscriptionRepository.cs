using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class SubscriptionRepository:RepositoryBase<Subscription>,ISubscriptionRepository
    {
        public SubscriptionRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
