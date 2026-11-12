using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
   public class CategoryRepository : RepositoryBase<Categories>,ICategoresRepository
    {
        public CategoryRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
