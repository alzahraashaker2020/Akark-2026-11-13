using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using AswaqnaDAL.Resources;
namespace AswaqnaBLL.Repository {
public class AdvertisingRepository {
readonly AswaknaContext db;public AdvertisingRepository(AswaknaContext db){this.db=db;}
public static bool NeedsListing(string kind)=>new[]{"feature","top","area","home","repost"}.Contains(kind);
public static bool Regional(string kind)=>kind=="bannerarea"||kind=="campaign";
public int Submit(int userId,AdvertisingRequestViewModel model) {
using var tx=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;
var request=BuildRequest(userId,model);db.AdvertisingRequests.Add(request);db.SaveChanges();tx?.Commit();return request.Id;
}
AdvertisingRequest BuildRequest(int userId,AdvertisingRequestViewModel model) {
var client=db.Clients.FirstOrDefault(c=>c.UserId==userId&&!c.DeleteState&&c.User.State==true);
var service=db.AdvertisingServices.AsNoTracking().FirstOrDefault(s=>s.Id==model.ServiceId&&s.State);
if(client==null)throw new ValidationException(Labels.AdRequestAccount);
if(service==null)throw new ValidationException(Labels.AdSelectService);
if(service.Price!=model.QuotedPrice)throw new ValidationException(Labels.AdPriceChanged);
if(model.StartsOn.Date<DateTime.UtcNow.Date||model.StartsOn.Date>DateTime.UtcNow.Date.AddDays(180))throw new ValidationException(Labels.AdDateInvalid);
var targets=Regional(service.Kind)?(model.AreaIds??new()).Concat(model.AreaId.HasValue?new[]{model.AreaId.Value}:Array.Empty<int>()).Distinct().ToList():new System.Collections.Generic.List<int>();
if(targets.Count>20||targets.Any(id=>id<=0)||db.Areaes.Count(a=>targets.Contains(a.Id))!=targets.Count)throw new ValidationException(Labels.AdAreaInvalid);
var needs= new[]{"feature","top","area","home","repost"}.Contains(service.Kind);
var order=model.OrderId.HasValue?new ClientSubscriptionRepository(db).VisibleOrders().FirstOrDefault(o=>o.Id==model.OrderId&&(o.ClientId==client.Id||(o.ClientId==null&&o.User_Id==userId))):null;
if(service.Kind=="repost"&&order!=null&&order.ClientId!=client.Id)throw new ValidationException(Labels.ServiceInvalid);
if(needs&&order==null)throw new ValidationException(Labels.AdListingRequired);
if(model.OrderId.HasValue&&order==null)throw new ValidationException(Labels.AdListingUnavailable);
if(!needs&&string.IsNullOrWhiteSpace(model.Brief))throw new ValidationException(Labels.AdBriefRequired);
if((service.Kind=="bannerarea"||(service.PricePerArea&&Regional(service.Kind)))&&targets.Count==0)throw new ValidationException(Labels.AdAreaRequired);
if(db.AdvertisingRequests.Any(r=>r.ClientId==client.Id&&r.ServiceId==service.Id&&r.OrderId==model.OrderId&&(needs||r.Brief==model.Brief)&&(r.Status==0||(r.Status==1&&r.EndsOn>model.StartsOn.Date&&r.StartsOn<model.StartsOn.Date.AddDays(service.DurationDays)))))throw new ValidationException(Labels.PackageUpgradePending);
var request=new AdvertisingRequest{ClientId=client.Id,RequestedByUserId=userId,ServiceId=service.Id,ServiceName=service.Name,ServiceNameEn=service.NameEn,Kind=service.Kind,Price=service.Price*(service.PricePerArea&&Regional(service.Kind)?Math.Max(1,targets.Count):1),UnitPrice=service.Price,PricePerArea=service.PricePerArea&&Regional(service.Kind),DurationDays=service.DurationDays,OrderId=order?.Id,AreaId=order?.Area_Id??(targets.Count>0?(int?)targets[0]:null),StartsOn=model.StartsOn.Date,EndsOn=model.StartsOn.Date.AddDays(service.DurationDays),CreatedOn=DateTime.UtcNow,Brief=model.Brief?.Trim(),Status=0};
var sub=db.CLientFeatureSubscriptions.FirstOrDefault(s=>s.CLientID==client.Id&&s.IsManaged&&s.IsActive&&(s.IsFreePlan||s.EndDate>model.StartsOn.Date));
if(service.Kind=="home"&&sub?.MonthlyHomepageCredits>0){var month=new DateTime(request.StartsOn.Year,request.StartsOn.Month,1);var next=month.AddMonths(1);var used=db.AdvertisingRequests.Count(r=>r.ClientId==client.Id&&r.Kind=="home"&&r.Price==0&&(r.Status==0||r.Status==1||r.Status==3)&&r.StartsOn>=month&&r.StartsOn<next);if(used<sub.MonthlyHomepageCredits)request.Price=0;}
if(model.UseIncluded){if(service.Kind!="project"||sub==null||sub.ProjectLimit<=0||sub.EndDate<=model.StartsOn.Date)throw new ValidationException(Labels.ServiceInvalid);var used=db.AdvertisingRequests.Count(r=>r.ClientId==client.Id&&r.Kind=="projectpage"&&(r.Status==0||r.Status==1)&&r.EndsOn>DateTime.UtcNow);if(used>=sub.ProjectLimit)throw new ValidationException(Labels.ServiceInvalid);request.Kind="projectpage";request.ServiceName="صفحة مشروع ضمن الباقة";request.ServiceNameEn="Included project page";request.Price=0;request.EndsOn=sub.EndDate??request.EndsOn;}
foreach(var area in targets)request.TargetAreas.Add(new AdvertisingRequestArea{AreaId=area});
return request;
}
System.Collections.Generic.List<AdvertisingRequest> BuildBatch(int userId,AdvertisingBatchRequestViewModel model) {
var ids=model.ServiceIds??new();if(ids.Count==0||ids.Count>20||ids.Distinct().Count()!=ids.Count)throw new ValidationException(Labels.AdSelectService);
var services=db.AdvertisingServices.AsNoTracking().Where(s=>ids.Contains(s.Id)&&s.State).ToList();if(services.Count!=ids.Count)throw new ValidationException(Labels.AdSelectService);
if(model.Brief?.Length>2000)throw new ValidationException(Labels.ServiceInvalid);
return services.Select(service=>BuildRequest(userId,new AdvertisingRequestViewModel{ServiceId=service.Id,AreaIds=model.AreaIds??new(),OrderId=NeedsListing(service.Kind)?model.OrderId:null,StartsOn=model.StartsOn,Brief=model.Brief,QuotedPrice=service.Price,UseIncluded=model.UseIncluded&&service.Kind=="project"})).ToList();
}
public System.Collections.Generic.List<AdvertisingRequest> QuoteBatch(int userId,AdvertisingBatchRequestViewModel model)=>BuildBatch(userId,model);
public System.Collections.Generic.List<int> SubmitBatch(int userId,AdvertisingBatchRequestViewModel model){
using var tx=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;
var rows=BuildBatch(userId,model);if(!model.QuotedTotal.HasValue||model.QuotedTotal.Value!=rows.Sum(r=>r.Price))throw new ValidationException(Labels.AdPriceChanged);
db.AdvertisingRequests.AddRange(rows);db.SaveChanges();tx?.Commit();return rows.Select(r=>r.Id).ToList();
}
public void Review(int id,int actorId,byte[] version,int decision,bool paid,string note) {
if(version?.Length!=8||!new[]{1,2,3}.Contains(decision)||string.IsNullOrWhiteSpace(note)||note.Length>1000)throw new ValidationException(Labels.ServiceInvalid);
using var tx=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;
var row=db.AdvertisingRequests.SingleOrDefault(r=>r.Id==id);if(row==null||!row.RowVersion.SequenceEqual(version)||(decision==3?row.Status!=1:row.Status!=0))throw new ValidationException(Labels.PackageUpgradeStatusChanged);
if(!db.AppUsers.Any(u=>u.Id==actorId&&u.RoleId==1&&u.State==true))throw new ValidationException(Labels.ServiceInvalid);
if(decision==1){

if((row.Price>0&&!paid)||row.StartsOn<DateTime.UtcNow.Date||!db.Clients.Any(c=>c.Id==row.ClientId&&!c.DeleteState&&c.User.State==true))throw new ValidationException(Labels.ServiceInvalid);
if(row.OrderId.HasValue&&!new ClientSubscriptionRepository(db).VisibleOrders().Any(o=>o.Id==row.OrderId))throw new ValidationException(Labels.ServiceInvalid);
if(new[]{"bannerhome","bannerarea","project"}.Contains(row.Kind)&&string.IsNullOrEmpty(row.ImageName))throw new ValidationException(Labels.ServiceInvalid);
var capacity=new[]{"projectpage","repost","campaign"}.Contains(row.Kind)?5000:new[]{"bannerhome","bannerarea","project"}.Contains(row.Kind)?1:2;
var targets=db.AdvertisingRequestAreas.Where(a=>a.RequestId==row.Id).Select(a=>(int?)a.AreaId).ToList();if(targets.Count==0)targets.Add(row.AreaId);
foreach(var target in targets)if(db.AdvertisingRequests.Count(r=>r.Id!=row.Id&&r.Status==1&&r.Kind==row.Kind&&(r.AreaId==target||r.TargetAreas.Any(a=>a.AreaId==target))&&r.StartsOn<row.EndsOn&&r.EndsOn>row.StartsOn)>=capacity)throw new ValidationException(Labels.AdPlacementUnavailable);
}
if(decision==1){row.ActivatedByUserId=actorId;row.ActivatedOn=DateTime.UtcNow;row.PaymentReference=row.Price>0?note.Trim():null;}
db.Entry(row).Property(r=>r.RowVersion).OriginalValue=version;row.Status=decision;row.ReviewNote=note.Trim();row.ReviewedByUserId=actorId;row.ReviewedOn=DateTime.UtcNow;db.SaveChanges();tx?.Commit();
}
}}
