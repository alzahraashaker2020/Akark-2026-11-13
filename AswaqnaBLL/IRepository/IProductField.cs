using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
    public interface IProductField:IRepository<ProductFields>
    {
        public List<ProductFields> GetProductFieldsByProductID(int id);
    }

}
