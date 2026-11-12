using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaDAL.Models;
using APIServices.IRepositories;
using AswaqnaDAL.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Aswaqnaa.Help;

namespace APIServices.Repositories
{
    public class OrdersRepository : RepositoryBase<Orders>, IOrdersRepository
    {
        private readonly AswaknaContext context;

        public OrdersRepository(AswaknaContext context) : base(context)
        {
            this.context = context;
        }

        public OrderViewModelToApi getOrderBy(int id)
        {
           
            Helper helper = new Helper();
            var order = new AswaqnaBLL.Repository.ClientSubscriptionRepository(context).VisibleOrders()
    .Include(q => q.Areaes)
    .ThenInclude(q => q.City)
    .ThenInclude(q => q.Governorates)
    .ThenInclude(q => q.Country)
    .Include(q => q.ProductsOrServices)
    .ThenInclude(q => q.Category)
    .Include(q => q.AppUsers)
    .Include(q => q.Image_Orders)
    .Include(q => q.TypeOfOrder)
    .Include(q => q.FaildsOrders)
    .Where(helper.GetPredecetoneOrder(id))
    .Select(q => helper.selectOrderViewModelApi(q)).FirstOrDefault();
            if(order==null)return null;
            var Failds = context.FaildsOrders
                .Include(e => e.ProductFields)
                .ThenInclude(e => e.Field)
                .Where(helper.GetAllFailds(id))
                .Select(e => helper.selectFaildsOrderViewModel(e)).ToList();

            var clientId=context.Orders.Where(o=>o.Id==id).Select(o=>o.ClientId).FirstOrDefault();
            var maxImages=clientId.HasValue?new AswaqnaBLL.Repository.ClientSubscriptionRepository(context).Effective(clientId.Value).MaxImages:8;
            var Images = context.ImageOrder
    .Where(helper.GetAllImage(id)).OrderBy(i=>i.Id).Take(maxImages)
    .Select(e => helper.selectImageOrderViewModel(e)).ToList();
            order.faildsOrder = Failds;
            order.imageOrders = Images;
            return order;
        
        }

        public IList<OrderViewModel> getOrderByQstringparameters(int? Gover_Id, int? city_Id, int? Area_Id, int? Category_Id, int? Product_Id, int? Type_Id, string MinPrice, string MaxPrice)
        {
            Helper helper = new Helper();

            var order = new AswaqnaBLL.Repository.ClientSubscriptionRepository(context).VisibleOrders()
                .Include(q => q.Areaes)
                .ThenInclude(q => q.City)
                .ThenInclude(q => q.Governorates)
                .ThenInclude(q => q.Country)
                .Include(q => q.ProductsOrServices)
                .ThenInclude(q => q.Category)
                .Include(q => q.FaildsOrders)
                .Include(q => q.AppUsers)
                .Include(q => q.Image_Orders)
                .Include(q => q.TypeOfOrder)
                .Where(helper.GetPredicateOrderByCondition(1, Gover_Id, city_Id, Area_Id, Category_Id, Product_Id, Type_Id, MinPrice, MaxPrice)) //1 countryEgypt
                .Select(q => helper.selectOrderViewModel(q)).ToList();
            return order;
        }
    }
}
