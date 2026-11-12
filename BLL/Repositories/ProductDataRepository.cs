using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
  public   class ProductDataRepository : RepositoryBase<ProductData>,IProductDataRepository
    {
        public ProductDataRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
