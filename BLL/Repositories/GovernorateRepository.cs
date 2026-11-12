using System;
using System.Collections.Generic;
using System.Text;
using APIServices.IRepositories;
using AswaqnaDAL.Models;

namespace APIServices.Repositories
{
     public class GovernorateRepository : RepositoryBase<Governorates>, IGovernorateRepository
    {
        public GovernorateRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
