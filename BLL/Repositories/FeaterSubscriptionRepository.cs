using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
  public  class FeaterSubscriptionRepository : RepositoryBase<FetureSubscription>,IFeaterSubscriptionRepository
    {
        public FeaterSubscriptionRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
