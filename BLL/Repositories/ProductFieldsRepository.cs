using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
   public  class ProductFieldsRepository : RepositoryBase<ProductFields>,IProductFieldsRepository
    {
        public ProductFieldsRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
