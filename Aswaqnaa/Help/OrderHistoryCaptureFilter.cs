using System.Security.Claims;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
namespace Aswaqnaa.Help
{
    public class OrderHistoryCaptureFilter : IActionFilter
    {
        readonly AswaknaContext db;
        public OrderHistoryCaptureFilter(AswaknaContext db){this.db=db;}
        public void OnActionExecuting(ActionExecutingContext context)
        {
            db.OrderHistorySource="Web";db.OrderHistoryActorId=null;
            if(context.HttpContext.User.Identity?.IsAuthenticated==true && int.TryParse(context.HttpContext.User.FindFirstValue(ClaimTypes.PrimarySid),out var id) && id>0 &&
                System.Linq.Queryable.Any(db.AppUsers.AsNoTracking(),u=>u.Id==id && u.State==true))db.OrderHistoryActorId=id;
        }
        public void OnActionExecuted(ActionExecutedContext context){}
    }
}
