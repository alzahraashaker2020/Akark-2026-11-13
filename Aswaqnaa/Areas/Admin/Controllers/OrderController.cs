using AswaqnaDAL.Resources;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Aswaqnaa.Help;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [ClientUserAccess]
    [ServiceFilter(typeof(ClientOrderAccessFilter))]
    public class OrderController : Controller
    {

        private readonly IRepository<ProductsOrServices> productsOrservices;
        private readonly IRepository<ProductFields> productFields;
        private readonly IProductDataRepository productDataClientField;
        private readonly IRepository<Orders> _Order;
        private readonly IRepository<TypeOfOrder> TypeOfOrder;
        private readonly IRepository<Areaes> Area;
        private readonly IRepository<AppUsers> AppUser;
        private readonly AswaknaContext Db;
        private readonly IWebHostEnvironment hostingEnvironment;
        private readonly IRepository<ImageOrder> imageorder;
        private readonly IRepository<FaildsOrder> faildsorder;
        private readonly IClientSubscriptionRepository subscriptions;
        private readonly ListingImageStorage listingImages;
        private readonly ILogger<OrderController> logger;

        public OrderController(IRepository<Orders> order, IProductDataRepository ProductDataClientField, IRepository<ProductsOrServices> ProductsOrservices, IRepository<TypeOfOrder> typeOfOrder
            , IRepository<Areaes> area, IRepository<AppUsers> appuser, AswaknaContext db, IWebHostEnvironment WebHostEnvironment, IRepository<ImageOrder> imageorder , IRepository<FaildsOrder> faildsorder,IClientSubscriptionRepository subscriptions,ListingImageStorage listingImages,ILogger<OrderController> logger)
        {

            productsOrservices = ProductsOrservices;

            productDataClientField = ProductDataClientField;

            _Order = order;
            TypeOfOrder = typeOfOrder;
            Area = area;
            AppUser = appuser;
            Db = db;
            hostingEnvironment = WebHostEnvironment;
            this.imageorder = imageorder;
            this.faildsorder = faildsorder;this.subscriptions=subscriptions;this.listingImages=listingImages;this.logger=logger;
        }
        [HttpGet]
        public IActionResult Index([Bind("Search,OwnerId,ProductId,TypeId,GovernorateId,Status,Featured,Sort,Page")] AdminOrderIndexViewModel model)
        {
            var now=DateTime.UtcNow;var today=now.Date;
            model.Search=model.Search?.Trim();
            if(model.Search?.Length>160)model.Search=model.Search.Substring(0,160);
            if(!new[]{"active","inactive","expired","scheduled","hidden"}.Contains(model.Status))model.Status=null;
            if(!new[]{"yes","no"}.Contains(model.Featured))model.Featured=null;
            if(!new[]{"oldest","priceAsc","priceDesc"}.Contains(model.Sort))model.Sort=null;
            var all=Db.Orders.AsNoTracking();
            var visible=subscriptions.VisibleOrders(now).Where(o=>o.AppUsers.State==true && o.DateIn<=today).Select(o=>o.Id);
            var featured=all.Where(o=>visible.Contains(o.Id) && o.OrderPromotions.Any(p=>p.StoppedOn==null && p.StartsOn<=now && p.EndsOn>now && p.AccessEndsOn>now)).Select(o=>o.Id);
            model.TotalListings=all.Count();model.ActiveListings=visible.Count();model.FeaturedListings=featured.Count();
            model.ExpiredListings=all.Count(o=>o.DateOut==null || o.DateOut<today);
            var query=all;
            if(!string.IsNullOrEmpty(model.Search))
            {
                var text=model.Search;var id=int.TryParse(text,out var parsed)?parsed:0;
                query=query.Where(o=>o.Id==id || o.Title.Contains(text) || o.Description.Contains(text));
            }
            if(model.OwnerId.HasValue)query=query.Where(o=>o.User_Id==model.OwnerId);
            if(model.ProductId.HasValue)query=query.Where(o=>o.Product_Id==model.ProductId);
            if(model.TypeId.HasValue)query=query.Where(o=>o.Type_Id==model.TypeId);
            if(model.GovernorateId.HasValue)query=query.Where(o=>o.Areaes.City.GovernmentId==model.GovernorateId);
            if(model.Status=="active")query=query.Where(o=>visible.Contains(o.Id));
            if(model.Status=="inactive")query=query.Where(o=>!o.State);
            if(model.Status=="expired")query=query.Where(o=>o.DateOut==null || o.DateOut<today);
            if(model.Status=="scheduled")query=query.Where(o=>o.State && o.DateIn>today && o.DateOut>=today);
            if(model.Status=="hidden")query=query.Where(o=>o.State && o.DateIn<=today && o.DateOut>=today && !visible.Contains(o.Id));
            if(model.Featured=="yes")query=query.Where(o=>featured.Contains(o.Id));
            if(model.Featured=="no")query=query.Where(o=>!featured.Contains(o.Id));
            model.ResultsCount=query.Count();model.PageSize=20;
            model.TotalPages=Math.Max(1,(int)Math.Ceiling(model.ResultsCount/(double)model.PageSize));
            model.Page=Math.Min(Math.Max(1,model.Page),model.TotalPages);
            var sorted=model.Sort=="oldest"?query.OrderBy(o=>o.DateIn).ThenBy(o=>o.Id):
                model.Sort=="priceAsc"?query.OrderBy(o=>o.Value).ThenByDescending(o=>o.Id):
                model.Sort=="priceDesc"?query.OrderByDescending(o=>o.Value).ThenByDescending(o=>o.Id):
                query.OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id);
            var rows=sorted.Skip((model.Page-1)*model.PageSize).Take(model.PageSize)
                .Include(o=>o.Areaes).ThenInclude(a=>a.City).ThenInclude(c=>c.Governorates).ThenInclude(g=>g.Country)
                .Include(o=>o.ProductsOrServices).ThenInclude(p=>p.Category).Include(o=>o.AppUsers)
                .Include(o=>o.OrderPromotions).Include(o=>o.Image_Orders).Include(o=>o.TypeOfOrder).ToList();
            var helper=new Helper();model.Items=rows.Select(o=>helper.selectOrderViewModel(o)).ToList();PropertyCardQuery.Complete(Db,model.Items);
            foreach(var item in model.Items)
            {
                var image=Path.GetFileName(item.UrlImag);
                item.UrlImag=!string.IsNullOrEmpty(image) && System.IO.File.Exists(Path.Combine(hostingEnvironment.WebRootPath,"images",image))?image:"property-placeholder.svg";
            }
            var viewIds=model.Items.Select(o=>o.Id).ToList();
            var viewCounts=Db.ListingViews.Where(v=>viewIds.Contains(v.OrderId)).GroupBy(v=>v.OrderId).Select(g=>new{Id=g.Key,Count=g.LongCount()}).ToDictionary(v=>v.Id,v=>v.Count);
            foreach(var row in model.Items)row.ListingViews=viewCounts.GetValueOrDefault(row.Id);
            var ids=model.Items.Select(o=>o.Id).ToList();model.VisibleIds=visible.Where(id=>ids.Contains(id)).ToHashSet();
            model.Owners=Db.AppUsers.AsNoTracking().Where(u=>Db.Orders.Any(o=>o.User_Id==u.Id)).OrderBy(u=>u.UserName)
                .Select(u=>new AdminOrderOptionViewModel{Id=u.Id,Name=u.RealName==null || u.RealName==""?u.UserName:u.RealName+" ("+u.UserName+")"}).ToList();
            model.Products=Db.ProductsOrServices.AsNoTracking().OrderBy(p=>p.Name).Select(p=>new AdminOrderOptionViewModel{Id=p.Id,Name=p.Name}).ToList();
            model.Types=Db.TypeOfOrders.AsNoTracking().OrderBy(p=>p.Id).Select(p=>new AdminOrderOptionViewModel{Id=p.Id,Name=p.Name}).ToList();
            model.Governorates=Db.Governorates.AsNoTracking().OrderBy(p=>p.Name).Select(p=>new AdminOrderOptionViewModel{Id=p.Id,Name=p.Name}).ToList();
            // Canonical normalized filter values are displayed, rather than unchecked query-string values.
            ModelState.Clear();return View(model);
        }

        public IActionResult MyOrder(int page=1)
        {
            var actor=HttpContext.Items["ClientUserContext"] as ClientUserContext;var at=DateTime.UtcNow;
            ViewBag.PackageSummary=User.IsInRole("Client") && actor!=null?subscriptions.Summary(actor.Client.Id,null,false):null;
            ViewBag.InterestCount=actor!=null && actor.CanManageInterests?Db.UserRequests.Count(r=>r.ClientId==actor.Client.Id && r.IsInterest):(int?)null;
            ViewBag.CanManageOrders=actor?.CanManageOrders??true;ViewBag.CanManagePromotions=actor?.CanManagePromotions??User.IsInRole("Admin");
            var owner=actor!=null?actor.Client.UserId:Db.AppUsers.Where(u=>u.UserName==User.Identity.Name).Select(u=>u.Id).First();
            var query=Db.Orders.AsNoTracking().Where(o=>actor!=null?(o.ClientId==actor.Client.Id || (o.ClientId==null && o.User_Id==owner)):o.User_Id==owner);
            var total=query.Count();var pages=Math.Max(1,(total+19)/20);page=Math.Clamp(page,1,pages);
            var ids=query.Select(o=>o.Id);var visible=subscriptions.VisibleOrders(at).Where(o=>ids.Contains(o.Id)).Select(o=>o.Id);
            ViewBag.ListingViews=Db.ListingViews.Where(v=>ids.Contains(v.OrderId)).LongCount();
            ViewBag.ListingViewsToday=Db.ListingViews.Where(v=>ids.Contains(v.OrderId)&&v.Day==at.Date).LongCount();
            ViewBag.TotalListings=total;ViewBag.TotalVisibleListings=visible.Count();ViewBag.Page=page;ViewBag.PageCount=pages;
            var rows=query.OrderByDescending(o=>o.DateIn).ThenByDescending(o=>o.Id).Skip((page-1)*20).Take(20).Select(PropertyCardQuery.Select(at)).ToList();
            var rowIds=rows.Select(o=>o.Id).ToList();
            var viewCounts=Db.ListingViews.Where(v=>rowIds.Contains(v.OrderId)).GroupBy(v=>v.OrderId).Select(g=>new{Id=g.Key,Count=g.LongCount()}).ToDictionary(v=>v.Id,v=>v.Count);
            foreach(var row in rows)row.ListingViews=viewCounts.GetValueOrDefault(row.Id);
            PropertyCardQuery.Complete(Db,rows);
            var pageIds=rows.Select(o=>o.Id).ToList();ViewBag.VisibleListingIds=visible.Where(id=>pageIds.Contains(id)).ToHashSet();
            return View(rows);
        }

        public IActionResult Details(int id)
        {
            var Details = Db.Orders.Where(q => q.Id == id).Any();
            if (Details)
            {
                Helper helper = new Helper();
                var order = Db.Orders
        .Include(q => q.Areaes)
        .ThenInclude(q => q.City)
        .ThenInclude(q => q.Governorates)
        .ThenInclude(q => q.Country)
        .Include(q => q.ProductsOrServices)
        .ThenInclude(q => q.Category)
        .Include(q => q.AppUsers)
        .Include(q => q.Image_Orders)
        .Include(q => q.TypeOfOrder)
        .Where(helper.GetPredecetoneOrder(id))
        .Select(q => helper.selectOrderViewModel(q)).FirstOrDefault();
                ViewBag.ImageOrder = imageorder.FindList(order.Id);
                var faildsorderall = faildsorder.FindList(order.Id);
                List<string> QtyFaild = new List<string>();
                foreach (var item in faildsorderall)
                {
                    QtyFaild.Add(
                        item.QtyFailds
                        );

                }
                order.FieldValues = QtyFaild;
                return View(order);
            }



            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        public IActionResult Delete(int id)
        {
            var Details = Db.Orders.Where(q => q.Id == id).Any();
            if (Details)
            {
                Helper helper = new Helper();
                var order = Db.Orders
        .Include(q => q.Areaes)
        .ThenInclude(q => q.City)
        .ThenInclude(q => q.Governorates)
        .ThenInclude(q => q.Country)
        .Include(q => q.ProductsOrServices)
        .ThenInclude(q => q.Category)
        .Include(q => q.AppUsers)
        .Include(q => q.Image_Orders)
        .Include(q => q.TypeOfOrder)
        .Where(helper.GetPredecetoneOrder(id))
        .Select(q => helper.selectOrderViewModel(q)).FirstOrDefault();
                ViewBag.ImageOrder = imageorder.FindList(order.Id);
                var faildsorderall = faildsorder.FindList(order.Id);
                List<string> QtyFaild = new List<string>();
                foreach (var item in faildsorderall)
                {
                    QtyFaild.Add(
                        item.QtyFailds
                        );

                }
                order.FieldValues = QtyFaild;
                return View(order);
            }



            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, OrderViewModel orderViewModel)
        {
            try
            {
                _Order.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

        public IActionResult Create()
        {
            ViewBag.Country = Db.Countres.ToList();
            ViewBag.Type = TypeOfOrder.List();
            ViewBag.Category = Db.Categories.ToList();
            return View();

        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(220000000)]
        [RequestFormLimits(MultipartBodyLengthLimit=220000000)]
        public IActionResult Create(OrderViewModel orderViewModel)
        {return SaveListing(orderViewModel,true);}

        public IActionResult Edit(int id)
            
        {

            ViewBag.Type = TypeOfOrder.List();
            ViewBag.Gover = Db.Governorates.ToList();
            ViewBag.City = Db.Cites.ToList();
            ViewBag.Area = Db.Areaes.ToList();
            ViewBag.Category = Db.Categories.ToList();
            ViewBag.Proudct = Db.ProductsOrServices.ToList();

            var GetData = Db.Orders.Where(Q => Q.Id == id).Any();
            if (GetData)
            {
                
                Helper helper = new Helper();
                var order = Db.Orders
        .Include(q => q.Areaes)
        .ThenInclude(q => q.City)
        .ThenInclude(q => q.Governorates)
        .ThenInclude(q => q.Country)
        .Include(q => q.ProductsOrServices)
        .ThenInclude(q => q.Category)
        .Include(q => q.AppUsers)
        .Include(q => q.Image_Orders)
        .Include(q => q.TypeOfOrder)
        .Where(helper.GetPredecetoneOrder(id))
        .Select(q => helper.selectOrderViewModel(q)).FirstOrDefault();
                ViewBag.ImageOrder = imageorder.FindList(order.Id);
                var faildsorderall = faildsorder.FindList(order.Id);
                List<string> QtyFaild = new List<string>();
                foreach (var item in faildsorderall)
                {
                    QtyFaild.Add(
                        item.QtyFailds
                        );

                }
                order.FieldValues = QtyFaild;
                return View(order);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(220000000)]
        [RequestFormLimits(MultipartBodyLengthLimit=220000000)]
        public IActionResult Edit(OrderViewModel orderViewModel)
        {return SaveListing(orderViewModel,false);}

        private IActionResult SaveListing(OrderViewModel model,bool creating)
        {
            var savedFiles=new List<string>();var removedFiles=new List<string>();
            var action=creating?nameof(Create):nameof(Edit);
            if(!ModelState.IsValid){PrepareListingForm(model);return View(action,model);}
            try
            {
                using var transaction=Db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                Orders order;
                if(creating)
                {
                    var owner=Db.AppUsers.Find(model.User_Id);if(owner==null)return BadRequest();
                    order=new Orders{User_Id=model.User_Id,ClientId=HttpContext.Items["OrderClientId"] as int?,State=owner.State==true,
                        CreatedByUserId=HttpContext.Items["OrderActorId"] as int?,CreatedOn=DateTime.UtcNow,
                        DateIn=model.DateIn.Date,DateOut=model.DateIn.Date.AddMonths(1)};
                }
                else
                {
                    order=Db.Orders.Find(model.Id);if(order==null)return NotFound();
                    order.UpdatedByUserId=HttpContext.Items["OrderActorId"] as int?;order.UpdatedOn=DateTime.UtcNow;
                }
                order.Area_Id=model.Area_Id;order.Product_Id=model.Product_Id;order.Type_Id=model.Type_Id;
                order.Title=model.Title;order.Description=model.Description;order.Value=model.Value;order.Latute=model.lat;order.Longute=model.longu;
                subscriptions.PrepareListing(order,creating);
                var current=creating?new List<ImageOrder>():Db.ImageOrder.Where(i=>i.ImageOrderId==order.Id).OrderBy(i=>i.Id).ToList();
                var remove=(model.RemoveImageIds??new List<int>()).Distinct().ToList();
                if(remove.Any(id=>!current.Any(i=>i.Id==id)))throw new ValidationException(ValidationMessages.PackageImageSelectionInvalid);
                var uploads=(model.Images??new List<IFormFile>()).Where(f=>f!=null).ToList();
                uploads.AddRange(new[]{model.Image1,model.Image2,model.Image3,model.Image4,model.Image5,model.Image6,model.Image7,model.Image8}.Where(f=>f!=null));
                var limit=order.ClientId.HasValue?subscriptions.Effective(order.ClientId.Value).MaxImages:8;
                if(current.Count-remove.Count+uploads.Count>limit)throw new ValidationException(string.Format(ValidationMessages.PackageImageLimit,limit));
                listingImages.Validate(uploads);
                if(creating)Db.Orders.Add(order);Db.SaveChanges();
                if(model.productFieldIds!=null)
                {
                    if(model.FieldValues==null || model.FieldValues.Count!=model.productFieldIds.Count)throw new ValidationException(ValidationMessages.PackageInvalid);
                    if(!creating)Db.FaildsOrders.RemoveRange(Db.FaildsOrders.Where(f=>f.OrderId==order.Id));
                    for(var i=0;i<model.productFieldIds.Count;i++)Db.FaildsOrders.Add(new FaildsOrder{OrderId=order.Id,IdFailds=model.productFieldIds[i],QtyFailds=model.FieldValues[i]});
                }
                foreach(var image in current.Where(i=>remove.Contains(i.Id))){removedFiles.Add(image.Url);Db.ImageOrder.Remove(image);}
                var remaining=current.Where(i=>!remove.Contains(i.Id)).ToList();
                foreach(var upload in uploads){var name=listingImages.Save(upload);savedFiles.Add(name);var image=new ImageOrder{ImageOrderId=order.Id,Url=name,Primery=false};Db.ImageOrder.Add(image);remaining.Add(image);}
                for(var i=0;i<remaining.Count;i++)remaining[i].Primery=i==0;
                Db.SaveChanges();transaction.Commit();listingImages.Delete(removedFiles.Where(name=>!Db.ImageOrder.Any(i=>i.Url==name)));
                TempData["PackageMessage"]=Messages.ListingSaved;return RedirectToAction(nameof(MyOrder));
            }
            catch(Exception ex)
            {
                listingImages.Delete(savedFiles);logger.LogError(ex,"Could not save listing.");
                Db.ChangeTracker.Clear();ModelState.AddModelError(string.Empty,ex is ValidationException?ex.Message:Messages.SaveFailed);
                PrepareListingForm(model);return View(action,model);
            }
        }
        private void PrepareListingForm(OrderViewModel model)
        {
            ViewBag.Country=Db.Countres.ToList();ViewBag.Type=TypeOfOrder.List();ViewBag.Category=Db.Categories.ToList();
            ViewBag.Gover=Db.Governorates.ToList();ViewBag.City=Db.Cites.ToList();ViewBag.Area=Db.Areaes.ToList();ViewBag.Proudct=Db.ProductsOrServices.ToList();
            ViewBag.ImageOrder=Db.ImageOrder.Where(i=>i.ImageOrderId==model.Id).ToList();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Pause(int id)
        {
            var order=Db.Orders.Find(id);if(order==null)return NotFound();order.State=false;
            order.UpdatedByUserId=HttpContext.Items["OrderActorId"] as int?;order.UpdatedOn=DateTime.UtcNow;_Order.Update(order);
            TempData["PackageMessage"]=Messages.ListingPaused;return RedirectToAction(nameof(MyOrder));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Republish(int id)
        {
            try{subscriptions.Republish(id,Convert.ToInt32(HttpContext.Items["OrderActorId"]));TempData["PackageMessage"]=Messages.ListingRenewed;}
            catch(ValidationException ex){TempData["PackageMessage"]=ex.Message;}
            return RedirectToAction(nameof(MyOrder));
        }
    }
}
