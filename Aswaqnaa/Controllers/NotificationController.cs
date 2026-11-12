using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.Controllers
{
    [Authorize,ClientUserAccess,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class NotificationController : Controller
    {
        private readonly AswaknaContext db;private readonly IClientUserRepository users;
        public NotificationController(AswaknaContext db,IClientUserRepository users){this.db=db;this.users=users;}
        [HttpGet]
        public IActionResult Feed()
        {
            if(!int.TryParse(User.FindFirstValue(ClaimTypes.PrimarySid),out var id))return Forbid();
            var user=db.AppUsers.AsNoTracking().FirstOrDefault(u=>u.Id==id && u.State==true);
            if(user==null)return Forbid();
            var role=user.RoleId;var expected=role==1?"Admin":role==2?"Client":role==3?"User":role==4?"Supervisor":role==5?"ClientUser":null;
            if(expected==null || !User.IsInRole(expected))return Forbid();
            var actor=(role==2 || role==5)?users.Resolve(id):null;
            if((role==2 || role==5) && (actor==null || actor.Client.User.State!=true))return Forbid();
            var admin=role==1;var owner=role==2;var cutoff=DateTime.UtcNow.AddDays(-14);var items=new List<BrowserNotificationViewModel>();
            var canInterests=admin || role==3 || actor?.CanManageInterests==true;
            if(canInterests)
            {
                var interests=db.UserRequests.AsNoTracking().Where(r=>r.IsInterest);
                if(role==3)interests=interests.Where(r=>r.UserId==id);else if(!admin){var clientId=actor.Client.Id;interests=interests.Where(r=>r.ClientId==clientId);}
                var scope=interests.Select(r=>r.RequestId);
                var messages=db.UserRequestMessages.AsNoTracking().Where(m=>scope.Contains(m.RequestId) && m.SenderId!=id && m.SentOn>=cutoff);
                if(role==3)messages=messages.Where(m=>m.FromClient);else if(!admin)messages=messages.Where(m=>!m.FromClient);
                foreach(var m in messages.OrderByDescending(m=>m.Id).Take(40).Select(m=>new{m.Id,m.RequestId,m.SentOn}).ToList())items.Add(new BrowserNotificationViewModel{Key="message:"+m.Id,Title=Labels.NotificationsMessage,Url="/UserRequest/Details/"+m.RequestId,OccurredOn=m.SentOn});
                foreach(var e in db.UserRequestEvents.AsNoTracking().Where(e=>scope.Contains(e.RequestId) && e.ActorId!=id && e.OccurredOn>=cutoff && e.EventType!="AccountLinked").OrderByDescending(e=>e.Id).Take(40).Select(e=>new{e.Id,e.RequestId,e.EventType,e.OccurredOn}).ToList())items.Add(new BrowserNotificationViewModel{Key="interest:"+e.Id,Title=e.EventType=="Created"?Labels.NotificationsNewInterest:Labels.NotificationsStatus,Url="/UserRequest/Details/"+e.RequestId,OccurredOn=e.OccurredOn});
            }
            if(admin){foreach(var d in db.ClientDocuments.AsNoTracking().Where(d=>d.SubmittedOn>=cutoff).OrderByDescending(d=>d.Id).Take(40).Select(d=>new{d.Id,d.SubmittedOn}).ToList())items.Add(new BrowserNotificationViewModel{Key="document-new:"+d.Id,Title=Labels.NotificationsDocumentNew,Url="/Admin/ClientDocumentReview/Details/"+d.Id,OccurredOn=d.SubmittedOn});}
            else if(actor?.CanManageDocuments==true){var clientId=actor.Client.Id;foreach(var d in db.ClientDocuments.AsNoTracking().Where(d=>d.ClientId==clientId && d.ReviewedOn>=cutoff).OrderByDescending(d=>d.ReviewedOn).Take(40).Select(d=>new{d.Id,d.Status,d.ReviewedOn}).ToList())items.Add(new BrowserNotificationViewModel{Key="document-review:"+d.Id+":"+d.Status,Title=Labels.NotificationsDocumentReview,Url="/Admin/ClientDocument",OccurredOn=d.ReviewedOn.Value});}
            if(admin || owner)
            {
                var upgrades=db.ClientPackageRequests.AsNoTracking();if(owner){var clientId=actor.Client.Id;upgrades=upgrades.Where(r=>r.ClientId==clientId && r.ReviewedOn>=cutoff);}else upgrades=upgrades.Where(r=>r.CreatedOn>=cutoff);
                foreach(var r in upgrades.OrderByDescending(r=>r.Id).Take(40).Select(r=>new{r.Id,r.Status,r.CreatedOn,r.ReviewedOn}).ToList())items.Add(new BrowserNotificationViewModel{Key=(admin?"upgrade-new:":"upgrade-review:")+r.Id+(admin?"":":"+r.Status),Title=admin?Labels.NotificationsUpgradeNew:Labels.NotificationsUpgradeReview,Url="/Admin/ClientPackageRequest/Details/"+r.Id,OccurredOn=admin?r.CreatedOn:r.ReviewedOn.Value});
            }
            if(admin || role==4){foreach(var c in db.Clients.AsNoTracking().Where(c=>!c.DeleteState && c.User.RoleId==2 && c.User.SubscrDate>=cutoff).OrderByDescending(c=>c.Id).Take(40).Select(c=>new{c.Id,c.User.SubscrDate}).ToList())items.Add(new BrowserNotificationViewModel{Key="merchant-new:"+c.Id,Title=Labels.NotificationsMerchantNew,Url="/Admin/User/ClientDetails/"+c.Id,OccurredOn=c.SubscrDate.Value});}
            if(actor!=null)
            {
                var clientId=actor.Client.Id;var today=DateTime.UtcNow.Date;var soon=today.AddDays(3);
                foreach(var o in db.Orders.AsNoTracking().Where(o=>(o.ClientId==clientId || (o.ClientId==null && o.User_Id==actor.Client.UserId)) && o.State && o.DateOut>=today && o.DateOut<=soon).OrderBy(o=>o.DateOut).Take(20).Select(o=>new{o.Id,o.DateOut}).ToList())items.Add(new BrowserNotificationViewModel{Key="listing-expiry:"+o.Id+":"+o.DateOut.Value.Ticks,Title=Labels.NotificationsListingExpiry,Url="/Admin/Order/Details/"+o.Id,OccurredOn=o.DateOut.Value.AddDays(-3)});
                if(owner){var end=DateTime.UtcNow.AddDays(7);foreach(var s in db.CLientFeatureSubscriptions.AsNoTracking().Where(s=>s.CLientID==clientId && s.IsManaged && s.IsActive && !s.IsFreePlan && s.EndDate>=DateTime.UtcNow && s.EndDate<=end).Select(s=>new{s.ID,s.EndDate}).ToList())items.Add(new BrowserNotificationViewModel{Key="subscription-expiry:"+s.ID+":"+s.EndDate.Value.Ticks,Title=Labels.NotificationsPlanExpiry,Url="/Admin/ClientSubscription",OccurredOn=s.EndDate.Value.AddDays(-7)});}
            }
            if(admin || role==4){var access=new AdminAccess(db);items=items.Where(n=>access.Link(User,n.Url)).ToList();}
            foreach(var item in items)item.OccurredOn=DateTime.SpecifyKind(item.OccurredOn,DateTimeKind.Utc);
            var permissionScope=expected+":"+((admin||role==4)?user.SecurityStamp:"")+":"+(actor?.Member?.SessionVersion??0)+":"+(actor?.CanManageInterests==true?1:0)+":"+(actor?.CanManageDocuments==true?1:0);
            // Reserve recent entries from each category so a busy chat does not hide reviews or registrations.
            var reserved=items.GroupBy(n=>n.Key.Split(':')[0]).SelectMany(g=>g.OrderByDescending(n=>n.OccurredOn).Take(2)).ToList();
            var reservedKeys=reserved.Select(n=>n.Key).ToHashSet();
            var feed=reserved.Concat(items.Where(n=>!reservedKeys.Contains(n.Key)).OrderByDescending(n=>n.OccurredOn).Take(Math.Max(0,40-reserved.Count))).OrderByDescending(n=>n.OccurredOn).ThenByDescending(n=>n.Key).Take(40).ToList();
            return Json(new{actor=id.ToString(),scope=id+":"+permissionScope,items=feed});
        }
    }
}
