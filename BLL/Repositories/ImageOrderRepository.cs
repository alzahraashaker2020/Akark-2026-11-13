using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public  class ImageOrderRepository : RepositoryBase<ImageOrder>,IImageOrderRepository
    {
        public ImageOrderRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
