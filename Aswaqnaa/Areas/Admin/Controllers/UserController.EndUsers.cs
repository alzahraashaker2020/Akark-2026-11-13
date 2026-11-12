using AswaqnaDAL.ViewModels;
using Aswaqnaa.Help;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.Areas.Admin.Controllers
{
    public partial class UserController
    {
        [HttpGet,Authorize(Roles="Admin,Supervisor")]
        public IActionResult EndUserEdit(int id)=>AccountAdministration.Edit(this,db,id,3);
        [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Admin,Supervisor")]
        public IActionResult EndUserEdit([FromRoute]int id,[Bind("Id,UserName,RealName,Email,Phone,Address,State")]AccountEditViewModel model)=>AccountAdministration.Edit(this,db,id,3,model);
        [HttpGet,Authorize(Roles="Admin,Supervisor")]
        public IActionResult EndUserDetails(int id)=>AccountAdministration.Details(this,db,id,3);
        [HttpGet,Authorize(Roles="Admin,Supervisor")]
        public IActionResult EndUserDelete(int id)=>AccountAdministration.Details(this,db,id,3,true);
        [HttpPost,ActionName("EndUserDelete"),ValidateAntiForgeryToken,Authorize(Roles="Admin,Supervisor")]
        public IActionResult EndUserDeleteConfirmed([FromRoute]int id)=>AccountAdministration.Delete(this,db,id,3);
    }
}
