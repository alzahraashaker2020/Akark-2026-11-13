using System;
using System.Linq;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aswaqnaa.Help
{
    public class ClientOrderAccessFilter : IActionFilter
    {
        private readonly IClientUserRepository users;private readonly AswaknaContext db;
        public ClientOrderAccessFilter(IClientUserRepository users,AswaknaContext db){this.users=users;this.db=db;}
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var principal=context.HttpContext.User;
            if(!int.TryParse(principal.FindFirstValue(ClaimTypes.PrimarySid),out var userId)){context.Result=new ForbidResult();return;}
            var admin=principal.IsInRole("Admin") || principal.IsInRole("Supervisor");
            var model=context.ActionArguments.Values.OfType<OrderViewModel>().FirstOrDefault();
            if(admin)
            {
                context.HttpContext.Items["OrderActorId"]=userId;
                if(model!=null && context.ActionDescriptor.RouteValues["action"]=="Create")
                    context.HttpContext.Items["OrderClientId"]=db.Clients.Where(c=>c.UserId==model.User_Id && !c.DeleteState).Select(c=>(int?)c.Id).FirstOrDefault();
                return;
            }
            if(!principal.IsInRole("Client") && !principal.IsInRole("ClientUser")){context.Result=new ForbidResult();return;}
            var actor=users.Resolve(userId);if(actor==null){context.Result=new ForbidResult();return;}
            var action=context.ActionDescriptor.RouteValues["action"];
            if(new[]{"Create","Edit","Delete","Pause","Republish"}.Contains(action) && !actor.CanManageOrders){context.Result=new ForbidResult();return;}
            context.HttpContext.Items["OrderActorId"]=userId;context.HttpContext.Items["OrderClientId"]=actor.Client.Id;
            context.HttpContext.Items["ClientUserContext"]=actor;
            if(model!=null){model.User_Id=actor.Client.UserId.Value;context.ModelState.Remove(nameof(model.User_Id));}
            if(action=="Index"){context.Result=new RedirectToActionResult("MyOrder","Order",new{area="Admin"});return;}
            if(action=="Details" || action=="Edit" || action=="Delete" || action=="Pause" || action=="Republish")
            {
                int id=model?.Id??0;if(context.ActionArguments.TryGetValue("id",out var value))id=Convert.ToInt32(value);
                if(context.HttpContext.Request.RouteValues.TryGetValue("id",out var route) && route!=null && int.TryParse(route.ToString(),out var routeId) && routeId!=id){context.Result=new BadRequestResult();return;}
                var order=db.Orders.FirstOrDefault(o=>o.Id==id);
                if(order==null || (order.ClientId!=actor.Client.Id && !(order.ClientId==null && order.User_Id==actor.Client.UserId))){context.Result=new NotFoundResult();return;}
            }
        }
        public void OnActionExecuted(ActionExecutedContext context){}
    }
}
