using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AswaqnaBLL.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Aswaqnaa.Help
{
    public class ClientUserAccessFilter : IAsyncActionFilter
    {
        private readonly IClientUserRepository users;
        public ClientUserAccessFilter(IClientUserRepository users) { this.users = users; }
        static bool controllerIsError(ActionExecutingContext context)=>context.ActionDescriptor.RouteValues.TryGetValue("controller",out var controller) && controller=="Home" && context.ActionDescriptor.RouteValues.TryGetValue("action",out var action) && action=="Error";
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var user = context.HttpContext.User;
            if(controllerIsError(context)){await next();return;}
            if(!user.IsInRole("ClientUser")) { await next(); return; }
            var action = context.ActionDescriptor as ControllerActionDescriptor;
            var controller = action?.ControllerName; var name = action?.ActionName;
            string area = null; action?.RouteValues.TryGetValue("area",out area);
            if((controller == "Login" && (name == "Logout" || name == "Login" || (string.IsNullOrEmpty(area) && (name == "Index" || name == "CreatNewUser")))) || (controller == "Language" && name == "Change") || (context.HttpContext.Request.Method=="GET" && string.IsNullOrEmpty(area) && controller=="Plans") ||
                (context.HttpContext.Request.Method == "GET" && string.IsNullOrEmpty(area) && controller == "Home" && new[] { "Index", "Details", "SingleDetails" }.Contains(name)))
            { await next(); return; }
            if(!int.TryParse(user.FindFirstValue(ClaimTypes.PrimarySid),out var id)) { context.Result = new ForbidResult(); return; }
            var actor = users.Resolve(id);
            if(actor?.Member == null || user.FindFirst("ClientUserVersion")?.Value != actor.Member.SessionVersion.ToString())
            { context.Result = new ForbidResult(); return; }
            var safe = action != null && (action.ControllerTypeInfo.IsDefined(typeof(ClientUserAccessAttribute),true) || action.MethodInfo.IsDefined(typeof(ClientUserAccessAttribute),true));
            var lookup = controller == "Login" && context.HttpContext.Request.Method == "GET" && new[] { "GetGovernmet", "GetCity", "GetArea", "GetProductData", "GetProduct", "GetProudct", "GetCategory" }.Contains(name);
            if(!safe && !lookup) { context.Result = new ForbidResult(); return; }
            context.HttpContext.Items["ClientUserContext"] = actor;
            await next();
        }
    }
}
