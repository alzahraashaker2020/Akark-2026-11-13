using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
  public   class IndustryCategoriesRepository : RepositoryBase<IndustryCategories>,IIndustryCategoriesRepository
    {
        public IndustryCategoriesRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
