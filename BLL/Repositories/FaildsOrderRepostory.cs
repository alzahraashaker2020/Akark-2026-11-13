using APIServices.IRepositories;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIServices.Repositories
{
  public  class FaildsOrderRepostory : RepositoryBase<FaildsOrder>, IFaildsOrderRepostory
    {
        public FaildsOrderRepostory(AswaknaContext context) : base(context)
        {

        }
    }
}
