using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
namespace Aswaqnaa.Controllers {
public class PlansController:Controller {
readonly AswaknaContext db;public PlansController(AswaknaContext db){this.db=db;}
public IActionResult Index()=>View(new PackageCardsViewModel{Plans=db.FetureSubscriptions.AsNoTracking().Where(p=>p.State&&p.IsConfigured).OrderBy(p=>p.MonthlyPrice).ToList()});
public IActionResult Project(int id){var now=System.DateTime.UtcNow;var campaign=db.AdvertisingRequests.AsNoTracking().FirstOrDefault(r=>r.Id==id&&r.Status==1&&r.StartsOn<=now&&r.EndsOn>now&&db.Clients.Any(c=>c.Id==r.ClientId&&!c.DeleteState&&c.User.State==true));if(campaign==null)return NotFound();var units=db.ProjectUnits.Where(u=>u.AdvertisingRequestId==id).Select(u=>u.OrderId);var rows=new AswaqnaBLL.Repository.ClientSubscriptionRepository(db).VisibleOrders().Where(o=>units.Contains(o.Id)).OrderByDescending(o=>o.Id).Take(300).Select(Aswaqnaa.Help.PropertyCardQuery.Select(now)).ToList();Aswaqnaa.Help.PropertyCardQuery.Complete(db,rows);ViewBag.Campaign=campaign;return View(rows);}
public IActionResult Promotions()=>View(db.AdvertisingServices.AsNoTracking().Where(s=>s.State).OrderBy(s=>s.Id).ToList());
}}
