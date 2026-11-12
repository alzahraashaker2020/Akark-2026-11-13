using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Aswaqnaa.Help
{
    public class Helper
    {

        public OrderViewModel selectOrderViewModel(Orders order)
        {
            return new OrderViewModel
            {
                AdvertiserPhone = order.AppUsers.RoleId==2 && order.AppUsers.State==true ? PropertyPresentation.Phone(order.AppUsers.Phone) : null,
                PhotoCount = order.Image_Orders?.Count ?? 0,
                PropertyArea = PropertyPresentation.Fact(order.FaildsOrders,"area"),
                Bedrooms = PropertyPresentation.Fact(order.FaildsOrders,"bed"),
                Bathrooms = PropertyPresentation.Fact(order.FaildsOrders,"bath"),
                Area_Id = order.Area_Id,
                Area_name = order.Areaes.Name,
                Category_Name = order.ProductsOrServices.Category.Name,
                Category_Id = order.ProductsOrServices.CategoryId.Value,
                city_Id = order.Areaes.CityId,
                city_name = order.Areaes.City.Name,
                Gover_Id = order.Areaes.City.GovernmentId,
                Gover_name = order.Areaes.City.Governorates.Name,
                Country_Id = order.Areaes.City.Governorates.CountryID,
                Country_name = order.Areaes.City.Governorates.Country.Name,
                Product_Id = order.Product_Id,
                Product_name = order.ProductsOrServices.Name,
                Value = order.Value,
                Id = order.Id,
                Type_Id = order.Type_Id,
                Type_name = order.TypeOfOrder.Name,
                Description = order.Description,
                lat = order.Latute,
                longu = order.Longute,
                DateIn = order.DateIn,
                DateOut = order.DateOut,
                State = order.State,
                IsFeatured = order.AppUsers.State==true && order.State && order.DateIn<=DateTime.UtcNow.Date && order.DateOut>=DateTime.UtcNow.Date && order.OrderPromotions!=null && order.OrderPromotions.Any(p=>p.StoppedOn==null && p.StartsOn<=DateTime.UtcNow && p.EndsOn>DateTime.UtcNow && p.AccessEndsOn>DateTime.UtcNow),
                FeaturedUntil = order.OrderPromotions?.Where(p=>p.StoppedOn==null && p.StartsOn<=DateTime.UtcNow && p.EndsOn>DateTime.UtcNow && p.AccessEndsOn>DateTime.UtcNow).Select(p=>(DateTime?)DateTime.SpecifyKind(p.EndsOn<p.AccessEndsOn?p.EndsOn:p.AccessEndsOn,DateTimeKind.Utc)).Max(),
                Title = order.Title,
                User_Id = order.User_Id,
                User_Name = string.IsNullOrWhiteSpace(order.AppUsers.RealName) ? order.AppUsers.UserName : order.AppUsers.RealName,
                UrlImag = order.Image_Orders.FirstOrDefault(e => e.Primery)?.Url ?? "noimgs.png"
            };
        }

        public OrderViewModelToApi selectOrderViewModelApi(Orders order)
        {
            return new OrderViewModelToApi
            {
                Area_Id = order.Area_Id,
                Area_name = order.Areaes.Name,
                Category_Name = order.ProductsOrServices.Category.Name,
                Category_Id = order.ProductsOrServices.CategoryId.Value,
                city_Id = order.Areaes.CityId,
                city_name = order.Areaes.City.Name,
                Gover_Id = order.Areaes.City.GovernmentId,
                Gover_name = order.Areaes.City.Governorates.Name,
                Country_Id = order.Areaes.City.Governorates.CountryID,
                Country_name = order.Areaes.City.Governorates.Country.Name,
                Product_Id = order.Product_Id,
                Product_name = order.ProductsOrServices.Name,
                Value = order.Value,
                Id = order.Id,
                Type_Id = order.Type_Id,
                Type_name = order.TypeOfOrder.Name,
                Description = order.Description,
                lat = order.Latute,
                longu = order.Longute,
                DateIn = order.DateIn,
                DateOut = order.DateOut,
                State = order.State,
                IsFeatured = order.AppUsers.State==true && order.State && order.DateIn<=DateTime.UtcNow.Date && order.DateOut>=DateTime.UtcNow.Date && order.OrderPromotions!=null && order.OrderPromotions.Any(p=>p.StoppedOn==null && p.StartsOn<=DateTime.UtcNow && p.EndsOn>DateTime.UtcNow && p.AccessEndsOn>DateTime.UtcNow),
                FeaturedUntil = order.OrderPromotions?.Where(p=>p.StoppedOn==null && p.StartsOn<=DateTime.UtcNow && p.EndsOn>DateTime.UtcNow && p.AccessEndsOn>DateTime.UtcNow).Select(p=>(DateTime?)DateTime.SpecifyKind(p.EndsOn<p.AccessEndsOn?p.EndsOn:p.AccessEndsOn,DateTimeKind.Utc)).Max(),
                Title = order.Title,
                User_Id = order.User_Id,
                User_Name = string.IsNullOrWhiteSpace(order.AppUsers.RealName) ? order.AppUsers.UserName : order.AppUsers.RealName,
                UrlImag = order.Image_Orders.FirstOrDefault(e => e.Primery)?.Url ?? "noimgs.png"
            };
        }

        public FaildsOrderViewModel selectFaildsOrderViewModel(FaildsOrder failds)
        {
            return new FaildsOrderViewModel
            {
                Id = failds.Id,
                IdFailds = failds.IdFailds,
                OrderId = failds.OrderId,
                NameFailds = failds.ProductFields.Field.Name,
                QtyFailds = failds.QtyFailds

            };
        }

        public ImageOrderViewModel selectImageOrderViewModel(ImageOrder image)
        {
            return new ImageOrderViewModel
            {
                Id = image.Id,
                ImageOrderId = image.ImageOrderId,
                Primery = image.Primery,
                Url = image.Url

            };
        }
        public Expression<Func<Orders, bool>> GetPredicateOrderByCondition(int? Country_Id, int? Gover_Id, int? city_Id, int? Area_Id, int? Category_Id, int? Product_Id, int? Type_Id, string MinPrice, string MaxPrice)
        {
            var predicate = PredicateBuilder.New<Orders>(q => q.Value >= double.Parse(MinPrice) && q.Value <= double.Parse(MaxPrice) && q.State && q.DateOut != null && q.DateOut.Value.Date >= DateTime.UtcNow.Date);
            if (Area_Id != null)
            {
                predicate = predicate.And(q => q.Area_Id == Area_Id);
            }
            if (Country_Id != null)
            {
                predicate = predicate.And(q => q.Areaes.City.Governorates.CountryID == Country_Id);
            }
            if (city_Id != null)
            {
                predicate = predicate.And(q => q.Areaes.CityId == city_Id);
            }
            if (Gover_Id != null)
            {
                predicate = predicate.And(q => q.Areaes.City.GovernmentId == Gover_Id);
            }
            if (Category_Id != null)
            {
                predicate = predicate.And(q => q.ProductsOrServices.CategoryId == Category_Id);
            }
            if (Product_Id != null)
            {
                predicate = predicate.And(q => q.Product_Id == Product_Id);
            }
            if (Type_Id != null)
            {
                predicate = predicate.And(q => q.Type_Id == Type_Id);
            }
            return predicate;
        }

        public Expression<Func<Orders, bool>> GetPredecetListOrder()
        {
            var predicate = PredicateBuilder.New<Orders>(q => q.State && q.DateOut != null && q.DateOut.Value.Date >= DateTime.UtcNow.Date);
            return predicate;
        }
        public Expression<Func<Orders, bool>> GetPredecetoneOrder( int id)
        {
            var predicate = PredicateBuilder.New<Orders>(q => q.Id ==id);
            return predicate;
        }

        public Expression<Func<Orders, bool>> GetPredecetoneOrderandUserID(int id, int userid)
        {
            var predicate = PredicateBuilder.New<Orders>(q => q.Id == id && q.User_Id == userid);

            return predicate;
        }

        public Expression<Func<Orders, bool>> GetPredecetOrdersbyUserID(int userid)
        {
            var predicate = PredicateBuilder.New<Orders>(q => q.User_Id == userid);

            return predicate;
        }

        public Expression<Func<FaildsOrder, bool>> GetAllFailds(int id)
        {
            var predicate = PredicateBuilder.New<FaildsOrder>(q => q.OrderId == id);

            return predicate;
        }

        public Expression<Func<ImageOrder, bool>> GetAllImage(int id)
        {
            var predicate = PredicateBuilder.New<ImageOrder>(q => q.ImageOrderId == id);

            return predicate;
        }

    }
}
