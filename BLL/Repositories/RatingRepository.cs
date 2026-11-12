using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
   public  class RatingRepository:RepositoryBase<Rating>,IRatingRepository
    {
        public RatingRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
