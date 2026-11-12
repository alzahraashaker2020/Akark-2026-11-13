using System.Threading.Tasks;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.ViewComponents{
 public class SiteContactViewComponent:ViewComponent{
  readonly AswaknaContext db;public SiteContactViewComponent(AswaknaContext db){this.db=db;}
  public async Task<IViewComponentResult> InvokeAsync()=>View(await db.SiteContactSettings.AsNoTracking().SingleOrDefaultAsync(s=>s.Id==1));
 }
}