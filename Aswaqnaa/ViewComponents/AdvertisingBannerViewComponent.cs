using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
namespace Aswaqnaa.ViewComponents {
public class AdvertisingBannerViewComponent:ViewComponent {
readonly AswaknaContext db;public AdvertisingBannerViewComponent(AswaknaContext db){this.db=db;}
public IViewComponentResult Invoke(int? areaId=null){var now=DateTime.UtcNow;var rows=db.AdvertisingRequests.AsNoTracking().Where(r=>r.Status==1&&r.StartsOn<=now&&r.EndsOn>now&&r.ImageName!=null&&(areaId.HasValue?r.Kind=="bannerarea"&&(r.AreaId==areaId||r.TargetAreas.Any(a=>a.AreaId==areaId)):r.Kind=="bannerhome"||r.Kind=="project")&&db.Clients.Any(c=>c.Id==r.ClientId&&!c.DeleteState&&c.User.State==true)).OrderBy(r=>r.Id).Take(100).ToList();return View(rows.Count==0?null:rows[(int)((now.Ticks/TimeSpan.TicksPerHour)%rows.Count)]);}
}}
