using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Mvc;
namespace AkarkAPI.Controllers
{
    [Route("api/[controller]"),ApiController]
    public class UsersController : ControllerBase
    {
        [Route("{operation}"),AcceptVerbs("GET","POST","PUT","PATCH","DELETE")]
        public IActionResult Retired(string operation)=>StatusCode(410,new{Message=Messages.SecurityLegacyUnavailable});
    }
}
