using System.Linq;
using System.Threading.Tasks;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.ViewComponents
{
    public class PackageCatalogViewComponent : ViewComponent
    {
        private readonly AswaknaContext db;
        public PackageCatalogViewComponent(AswaknaContext db){this.db=db;}
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var plans=await db.FetureSubscriptions.AsNoTracking().Where(p=>p.IsConfigured && p.State).OrderBy(p=>p.MonthlyPrice).ThenBy(p=>p.Id).ToListAsync();
            return View(new PackageCardsViewModel{Plans=plans});
        }
    }
}
