using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Aswaqnaa.Models;
using Aswaqnaa.Extensions;
using AswaqnaBLL;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using System.Diagnostics.Eventing.Reader;
using AswaqnaBLL.Repository;    
using System.Runtime.CompilerServices;
using System.Globalization;
using System.Security.Claims;
using Aswaqnaa.Extensions.Alerts;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using LinqKit;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Mvc.Rendering;
using X.PagedList;
using X.PagedList.Extensions;

namespace Aswaqnaa.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<Categories> _Category;
        private readonly ISavedOrders savedOrdersobj;
        private readonly IRepository<Orders> _Order;
        private readonly AswaknaContext db;
        private readonly IRepository<ImageOrder> imageorder;
        private readonly IRepository<FaildsOrder> faildsorder;


        public HomeController(IRepository<Categories> Category,ISavedOrders savedOrdersobj, IRepository<Orders> Order, AswaknaContext db, IRepository<ImageOrder> imageorder, IRepository<FaildsOrder> faildsorder)
        {
            this.db = db;
            _Category = Category;
            this.savedOrdersobj = savedOrdersobj;
            _Order = Order;
            this.imageorder = imageorder;
            this.faildsorder = faildsorder;

        }


        [Microsoft.AspNetCore.Authorization.AllowAnonymous,IgnoreAntiforgeryToken,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
        public IActionResult Error()=>View("~/Views/Shared/Error.cshtml",new ErrorViewModel{RequestId=Activity.Current?.Id??HttpContext.TraceIdentifier});

        private void BindSavedCards(IEnumerable<OrderViewModel> models)
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var actor))return;
            var cards=models.ToList();var ids=cards.Select(c=>c.Id).Distinct().ToList();
            var saved=db.SavedOrders.AsNoTracking().Where(s=>s.UserId==actor && ids.Contains(s.OrderId)).Select(s=>new{s.ID,s.OrderId}).ToList();
            foreach(var card in cards)card.SavedOrderId=saved.Where(s=>s.OrderId==card.Id).Select(s=>(int?)s.ID).FirstOrDefault();
        }
        private void SearchLists()
        {
            ViewBag.Govers=new SelectList(db.Governorates.AsNoTracking().OrderBy(g=>g.Id),"Id","Name").ToList();
            ViewBag.Typeorder=db.TypeOfOrders.AsNoTracking().ToList();ViewBag.Category=db.Categories.AsNoTracking().ToList();
        }
        private static string SearchPrice(string input,out bool valid)
        {
            valid=true;if(string.IsNullOrWhiteSpace(input))return null;
            var value=new string(input.Trim().Where(c=>c!='\u061c' && c!='\u200e' && c!='\u200f').Select(c=>c>='٠'&&c<='٩'?(char)('0'+c-'٠'):c>='۰'&&c<='۹'?(char)('0'+c-'۰'):c=='٫'?'.':c).ToArray());
            if(!double.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out var amount)||!double.IsFinite(amount)||amount<0){valid=false;return input;}
            return amount.ToString("R",CultureInfo.InvariantCulture);
        }
        private void SearchLookups(searchParams filters)
        {
            SearchLists();
            ViewBag.Cities=new SelectList(db.Cites.AsNoTracking().Where(c=>filters.Gover_Id.HasValue?c.GovernmentId==filters.Gover_Id:c.Id==filters.city_Id).OrderBy(c=>c.Name),"Id","Name",filters.city_Id).ToList();
            ViewBag.Areas=new SelectList(db.Areaes.AsNoTracking().Where(a=>filters.city_Id.HasValue?a.CityId==filters.city_Id:a.Id==filters.Area_Id).OrderBy(a=>a.Name),"Id","Name",filters.Area_Id).ToList();
            ViewBag.Products=new SelectList(db.ProductsOrServices.AsNoTracking().Where(p=>filters.Category_Id.HasValue?p.CategoryId==filters.Category_Id:p.Id==filters.Product_Id).OrderBy(p=>p.Name),"Id","Name",filters.Product_Id).ToList();
        }
        public IActionResult Index(string STips,int? page)
        {
            const int pageSize=9;
            ViewBag.searchTips=STips;SearchLists();var at=DateTime.UtcNow;var repo=new ClientSubscriptionRepository(db);
            var featured=repo.FeaturedOrders(at).AsNoTracking().OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id).Take(2).Select(PropertyCardQuery.Select(at)).ToList();
            var query=repo.VisibleOrders(at).AsNoTracking().Where(new Helper().GetPredecetListOrder());
            var total=query.Count();var number=Math.Clamp(page??1,1,Math.Max(1,(total+pageSize-1)/pageSize));
            featured=AdvertisingPlacement.Cards(db,query,new[]{"home","feature"}).Concat(featured).GroupBy(c=>c.Id).Select(g=>g.First()).Take(2).ToList();
            var items=OrganicListingPage.Load(query,page??1,"newest",at,total,out var paginationTotal,featured);
            number=Math.Clamp(page??1,1,Math.Max(1,(paginationTotal+pageSize-1)/pageSize));ViewBag.ActualResultCount=total;

            featured=featured.Where(c=>!items.Any(i=>i.Id==c.Id)).ToList();
            PropertyCardQuery.Complete(db,items.Concat(featured));ViewBag.FeaturedOrder=featured;BindSavedCards(items.Concat(featured));
            return View(new HomeViewModel{OrderList=new StaticPagedList<OrderViewModel>(items,number,pageSize,paginationTotal)});
        }
        [HttpGet]
        public IActionResult Details(int? Country_Id,int? Gover_Id,int? city_Id,int? Area_Id,int? Category_Id,int? Product_Id,int? Type_Id,string MinPrice,string MaxPrice,int? page,string Sort=null)
        {
            const int pageSize=9;
            MinPrice=SearchPrice(MinPrice,out var minValid);MaxPrice=SearchPrice(MaxPrice,out var maxValid);
            if(!minValid)ModelState.AddModelError(nameof(MinPrice),AswaqnaDAL.Resources.ValidationMessages.PropertyPriceInvalid);
            if(!maxValid)ModelState.AddModelError(nameof(MaxPrice),AswaqnaDAL.Resources.ValidationMessages.PropertyPriceInvalid);
            double? min=minValid&&MinPrice!=null?double.Parse(MinPrice,CultureInfo.InvariantCulture):null;
            double? max=maxValid&&MaxPrice!=null?double.Parse(MaxPrice,CultureInfo.InvariantCulture):null;
            // Accept old bookmarked links without forwarding their artificial maximum-price sentinel.
            if(max==double.MaxValue){max=null;MaxPrice=null;}
            if(min.HasValue&&max.HasValue&&min>max)ModelState.AddModelError(nameof(MaxPrice),AswaqnaDAL.Resources.ValidationMessages.PropertyPriceRangeInvalid);
            Sort=new[]{"price-asc","price-desc"}.Contains(Sort)?Sort:"newest";
            var filters=new searchParams{Sort=Sort,Country_Id=Country_Id,Gover_Id=Gover_Id,Area_Id=Area_Id,city_Id=city_Id,Category_Id=Category_Id,Product_Id=Product_Id,Type_Id=Type_Id,MinPrice=MinPrice,MaxPrice=MaxPrice};
            ViewBag.SearchPrms=filters;SearchLookups(filters);
            var at=DateTime.UtcNow;var repo=new ClientSubscriptionRepository(db);
            var query=repo.VisibleOrders(at).AsNoTracking().Where(o=>o.Areaes.City.Governorates.CountryID==(Country_Id??1));
            if(Gover_Id.HasValue)query=query.Where(o=>o.Areaes.City.GovernmentId==Gover_Id);
            if(city_Id.HasValue)query=query.Where(o=>o.Areaes.CityId==city_Id);
            if(Area_Id.HasValue)query=query.Where(o=>o.Area_Id==Area_Id);
            if(Category_Id.HasValue)query=query.Where(o=>o.ProductsOrServices.CategoryId==Category_Id);
            if(Product_Id.HasValue)query=query.Where(o=>o.Product_Id==Product_Id);
            if(Type_Id.HasValue)query=query.Where(o=>o.Type_Id==Type_Id);
            if(min.HasValue)query=query.Where(o=>o.Value>=min.Value);
            if(max.HasValue)query=query.Where(o=>o.Value<=max.Value);
            if(!ModelState.IsValid)query=query.Where(o=>false);
            var total=query.Count();var number=Math.Clamp(page??1,1,Math.Max(1,(total+pageSize-1)/pageSize));
            var sorted=Sort=="price-asc"?query.OrderBy(o=>o.Value).ThenByDescending(o=>o.Id):Sort=="price-desc"?query.OrderByDescending(o=>o.Value).ThenByDescending(o=>o.Id):query.OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id);
            var paid=AdvertisingPlacement.Cards(db,query,new[]{"top","area","feature"});
            if(paid.Count<2){var paidIds=paid.Select(c=>c.Id).ToList();paid.AddRange(query.Where(o=>!paidIds.Contains(o.Id)&&o.OrderPromotions.Any(p=>p.StoppedOn==null&&p.StartsOn<=at&&p.EndsOn>at&&p.AccessEndsOn>at)).OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id).Take(2-paid.Count).Select(PropertyCardQuery.Select(at)).ToList());}
            var rows=OrganicListingPage.Load(query,page??1,Sort,at,total,out var paginationTotal,paid);
            number=Math.Clamp(page??1,1,Math.Max(1,(paginationTotal+pageSize-1)/pageSize));ViewBag.ActualResultCount=total;
            var ids=rows.Select(o=>o.Id).ToList();
            var featured=paid.Where(c=>!rows.Any(r=>r.Id==c.Id)).ToList();
            PropertyCardQuery.Complete(db,rows.Concat(featured));ViewBag.FeaturedOrder=featured;BindSavedCards(rows.Concat(featured));
            return View(new HomeViewModel{OrderList=new StaticPagedList<OrderViewModel>(rows,number,pageSize,paginationTotal)});
        }

        [HttpGet]
        public IActionResult SingleDetails(int id)
        {
            var at=DateTime.UtcNow;var repo=new ClientSubscriptionRepository(db);
            var order=repo.VisibleOrders(at).AsNoTracking().Where(o=>o.Id==id).Select(PropertyCardQuery.Select(at)).FirstOrDefault();
            if(order==null)return NotFound();
            ListingViewCounter.Record(db,HttpContext,id,order.User_Id,order.ClientId);
            var limit=order.ClientId.HasValue?repo.Effective(order.ClientId.Value,at).MaxImages:8;
            ViewBag.ImageOrder=db.ImageOrder.AsNoTracking().Where(i=>i.ImageOrderId==id).OrderBy(i=>i.Id).Take(limit).ToList();
            ViewBag.Failds=db.FaildsOrders.AsNoTracking().Include(f=>f.ProductFields).ThenInclude(f=>f.Field).Where(f=>f.OrderId==id).Select(f=>new Helper().selectFaildsOrderViewModel(f)).ToList();
            var featured=repo.FeaturedOrders(at).AsNoTracking().Where(o=>o.Id!=id && o.Area_Id==order.Area_Id && o.Type_Id==order.Type_Id).OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id).Take(2).Select(PropertyCardQuery.Select(at)).ToList();
            PropertyCardQuery.Complete(db,new[]{order}.Concat(featured));ViewBag.FeaturedOrder=featured;BindSavedCards(new[]{order}.Concat(featured));ViewBag.Saved=order.SavedOrderId.HasValue;
            return View(order);
        }
    }
}
