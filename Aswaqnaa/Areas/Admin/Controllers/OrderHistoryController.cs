using AswaqnaBLL.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    [ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
    public class OrderHistoryController : Controller
    {
        readonly IOrderHistoryRepository history;
        public OrderHistoryController(IOrderHistoryRepository history){this.history=history;}
        public IActionResult Index(int? clientId,string search,bool deletedOnly=false,int page=1)
        {search=search?.Trim();if(search?.Length>100)search=search.Substring(0,100);return View(history.List(clientId,search,deletedOnly,page));}
        public IActionResult Details(int id,int page=1)
        {var model=history.Details(id,page);return model==null?(IActionResult)NotFound():View(model);}
    }
}
