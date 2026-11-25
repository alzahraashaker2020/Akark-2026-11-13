using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace Aswaqnaa.Help
{
    public static class PropertyCardQuery
    {
        // Scalar projection: never joins the image/specification/promotion collections together.
        public static Expression<Func<Orders,OrderViewModel>> Select(DateTime at)
        {
            var today=at.Date;
            return o=>new OrderViewModel{
                Id=o.Id,ClientId=o.ClientId,Area_Id=o.Area_Id,Area_name=o.Areaes.Name,
                city_Id=o.Areaes.CityId,city_name=o.Areaes.City.Name,Gover_Id=o.Areaes.City.GovernmentId,
                Gover_name=o.Areaes.City.Governorates.Name,Country_Id=o.Areaes.City.Governorates.CountryID,
                Country_name=o.Areaes.City.Governorates.Country.Name,Product_Id=o.Product_Id,
                Product_name=o.ProductsOrServices.Name,Category_Id=o.ProductsOrServices.CategoryId.Value,
                Category_Name=o.ProductsOrServices.Category.Name,Type_Id=o.Type_Id,Type_name=o.TypeOfOrder.Name,
                Title=o.Title,Description=o.Description,Value=o.Value,DateIn=o.DateIn,DateOut=o.DateOut,State=o.State,
                lat=o.Latute,longu=o.Longute,User_Id=o.User_Id,
                User_Name=o.AppUsers.RealName==null || o.AppUsers.RealName==""?o.AppUsers.UserName:o.AppUsers.RealName,
                AdvertiserImage=o.AppUsers.Image,
                AdvertiserPhone=o.AppUsers.RoleId==2 && o.AppUsers.State==true?o.AppUsers.Phone:null,
                UrlImag=o.Image_Orders.Where(i=>i.Primery).OrderBy(i=>i.Id).Select(i=>i.Url).FirstOrDefault()??"noimgs.png",
                PhotoCount=o.Image_Orders.Count(),
                IsFeatured=o.AppUsers.State==true && o.State && o.DateIn<=today && o.DateOut>=today && o.OrderPromotions.Any(p=>p.StoppedOn==null && p.StartsOn<=at && p.EndsOn>at && p.AccessEndsOn>at),
                FeaturedUntil=o.OrderPromotions.Where(p=>p.StoppedOn==null && p.StartsOn<=at && p.EndsOn>at && p.AccessEndsOn>at).Select(p=>(DateTime?)(p.EndsOn<p.AccessEndsOn?p.EndsOn:p.AccessEndsOn)).Max()
            };
        }
        public static void Complete(AswaknaContext db,IEnumerable<OrderViewModel> source)
        {
            var cards=source.ToList();if(cards.Count==0)return;
            var ids=cards.Select(c=>c.Id).Distinct().ToList();
            var clientIds=cards.Where(c=>c.ClientId.HasValue).Select(c=>c.ClientId.Value).Distinct().ToList();
            var verifiedTypes=db.ClientTypeDocuments.AsNoTracking().Where(r=>r.State&&r.IsRequired&&r.DocumentType.State).Select(r=>new{r.Id,r.ClientTypeId}).ToList();
            var documents=db.ClientDocuments.AsNoTracking().Where(d=>clientIds.Contains(d.ClientId)).Select(d=>new{d.ClientId,d.ClientTypeDocumentId,d.Status,d.ReviewedByUserId,d.ExpiryDate,d.Version}).ToList().GroupBy(d=>new{d.ClientId,d.ClientTypeDocumentId}).Select(g=>g.OrderByDescending(d=>d.Version).First()).ToList();
            var clientTypes=db.Clients.Where(c=>clientIds.Contains(c.Id)).Select(c=>new{c.Id,c.ClientTypeId}).ToDictionary(c=>c.Id,c=>c.ClientTypeId);
            foreach(var card in cards){if(!card.ClientId.HasValue||!clientTypes.TryGetValue(card.ClientId.Value,out var typeId))continue;var required=verifiedTypes.Where(r=>r.ClientTypeId==typeId).ToList();card.IsVerifiedAccount=required.Count>0&&required.All(r=>documents.Any(d=>d.ClientId==card.ClientId&&d.ClientTypeDocumentId==r.Id&&d.Status==1&&d.ReviewedByUserId!=null&&(d.ExpiryDate==null||d.ExpiryDate>=DateTime.UtcNow.Date)));}
            var types=db.Clients.AsNoTracking().Where(c=>clientIds.Contains(c.Id)).Select(c=>new{c.Id,Name=c.ClientType.Name,NameEn=c.ClientType.NameEn,Image=c.User.Image}).ToDictionary(c=>c.Id);
            foreach(var card in cards)if(card.ClientId.HasValue && types.TryGetValue(card.ClientId.Value,out var type)){card.AdvertiserImage=type.Image;card.MerchantTypeName=type.Name;card.MerchantTypeNameEn=type.NameEn;}
            var now=DateTime.UtcNow;
            var paid=db.AdvertisingRequests.AsNoTracking().Where(r=>r.OrderId.HasValue&&ids.Contains(r.OrderId.Value)&&r.Status==1&&r.StartsOn<=now&&r.EndsOn>now&&new[]{"feature","top","area","home"}.Contains(r.Kind)).Select(r=>new{Id=r.OrderId.Value,r.EndsOn}).ToList().GroupBy(r=>r.Id).ToDictionary(g=>g.Key,g=>g.Max(r=>r.EndsOn));
            foreach(var card in cards)if(paid.TryGetValue(card.Id,out var end)){card.IsSponsored=true;card.IsFeatured=true;if(!card.FeaturedUntil.HasValue||end>card.FeaturedUntil)card.FeaturedUntil=end;}
            var facts=db.FaildsOrders.AsNoTracking().Where(f=>ids.Contains(f.OrderId))
                .Select(f=>new{f.OrderId,f.QtyFailds,Name=f.ProductFields.Field.Name}).ToList()
                .GroupBy(f=>f.OrderId).ToDictionary(g=>g.Key,g=>g.Select(f=>new FaildsOrder{QtyFailds=f.QtyFailds,ProductFields=new ProductFields{Field=new Fields{Name=f.Name}}}).ToList());
            foreach(var c in cards){c.AdvertiserPhone=PropertyPresentation.Phone(c.AdvertiserPhone);c.FeaturedUntil=c.FeaturedUntil.HasValue?DateTime.SpecifyKind(c.FeaturedUntil.Value,DateTimeKind.Utc):null;
                if(facts.TryGetValue(c.Id,out var rows)){c.PropertyArea=PropertyPresentation.Fact(rows,"area");c.Bedrooms=PropertyPresentation.Fact(rows,"bed");c.Bathrooms=PropertyPresentation.Fact(rows,"bath");}}
        }
    }
}
