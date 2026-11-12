using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;

namespace APIServices.IRepositories
{
  public  interface IOrdersRepository:IRepositoryBase<Orders>
    {
        public IList<OrderViewModel> getOrderByQstringparameters
             ( int? Gover_Id, int? city_Id, int? Area_Id, int? Category_Id, int? Product_Id, int? Type_Id, string MinPrice, string MaxPrice);

        public OrderViewModelToApi getOrderBy(int id );
    }
}
