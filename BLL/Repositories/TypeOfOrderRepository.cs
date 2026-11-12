using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
   public class TypeOfOrderRepository:RepositoryBase<TypeOfOrder>,ITypeOfOrderRepository
    {
        public TypeOfOrderRepository(AswaknaContext context) : base(context)
        {

        }
    }
}
