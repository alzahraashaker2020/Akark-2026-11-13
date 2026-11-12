using System.Security.Claims;
using System.Threading.Tasks;
using AswaqnaDAL.Models;
using AswaqnaBLL.IRepository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Aswaqnaa.Help
{
    public static class AccountCookieEvents
    {
        public static async Task Validate(CookieValidatePrincipalContext context)
        {
            var principal=context.Principal;var services=context.HttpContext.RequestServices;
            var db=services.GetRequiredService<AswaknaContext>();
            var user=int.TryParse(principal.FindFirstValue(ClaimTypes.PrimarySid),out var id)?await db.AppUsers.AsNoTracking().Include(u=>u.Role).FirstOrDefaultAsync(u=>u.Id==id):null;
            var valid=user?.State==true && user.Role!=null && principal.FindFirstValue(ClaimTypes.Role)==user.Role.Name &&
                principal.Identity.Name==user.UserName && !string.IsNullOrEmpty(user.SecurityStamp) && principal.FindFirstValue("AccountSecurityStamp")==user.SecurityStamp;
            if(valid && principal.IsInRole("Client"))valid=services.GetRequiredService<IClientUserRepository>().Resolve(id)!=null;
            if(valid && principal.IsInRole("ClientUser"))
            {var actor=services.GetRequiredService<IClientUserRepository>().Resolve(id);valid=actor?.Member!=null && principal.FindFirstValue("ClientUserVersion")==actor.Member.SessionVersion.ToString();}
            if(!valid){context.RejectPrincipal();await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);}
        }
    }
}
