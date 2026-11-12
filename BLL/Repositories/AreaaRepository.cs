using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
namespace APIServices.Repositories
{
  public   class AreaaRepository : RepositoryBase<Areaes> , IAreaaRepository
    {
        public AreaaRepository( AswaknaContext context):base(context)
        {

        }
    }
}
