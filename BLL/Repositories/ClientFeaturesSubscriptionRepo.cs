using System;
using System.Collections.Generic;
using System.Text;
using APIServices.IRepositories;
using AswaqnaDAL.Models;

namespace APIServices.Repositories
{
    public class ClientFeaturesSubscriptionRepo:RepositoryBase<CLientFeatureSubscription>,IClientFeaturesSubscription
    {
        public ClientFeaturesSubscriptionRepo(AswaknaContext context) : base(context)
        {

        }
    }
}
