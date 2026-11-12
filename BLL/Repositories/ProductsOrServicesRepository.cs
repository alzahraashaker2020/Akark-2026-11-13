using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;

namespace APIServices.Repositories
{
   public  class ProductsOrServicesRepository : RepositoryBase<ProductsOrServices>,IProductsOrServicesRepository
    {
        public ProductsOrServicesRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
