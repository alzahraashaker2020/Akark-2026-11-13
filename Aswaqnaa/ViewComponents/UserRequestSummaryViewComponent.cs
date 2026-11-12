using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AswaqnaBLL.IRepository;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.ViewComponents
{
    public class UserRequestSummaryViewComponent : ViewComponent
    {
        private readonly IUserRequest requests;
        public UserRequestSummaryViewComponent(IUserRequest requests){this.requests=requests;}
        public IViewComponentResult Invoke()
        {
            if(User?.Identity?.IsAuthenticated!=true || !int.TryParse(HttpContext.User.FindFirstValue(ClaimTypes.PrimarySid),out var id))return Content(string.Empty);
            try{if(!requests.CanUseInterests(id))return Content(string.Empty);ViewBag.Poll=!HttpContext.User.IsInRole("Admin");return View(requests.UnreadInterests(id));}
            catch(ValidationException){return Content(string.Empty);}
        }
    }
}
