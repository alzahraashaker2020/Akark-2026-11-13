using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Mvc.Filters;
namespace AkarkAPI.Help
{
    public class OrderHistorySourceFilter : IActionFilter
    {
        readonly AswaknaContext db;
        public OrderHistorySourceFilter(AswaknaContext db){this.db=db;}
        public void OnActionExecuting(ActionExecutingContext context){db.OrderHistorySource="Api";db.OrderHistoryActorId=null;}
        public void OnActionExecuted(ActionExecutedContext context){}
    }
}
