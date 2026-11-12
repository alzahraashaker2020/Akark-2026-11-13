using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.Help
{
    // Shared presentation workflow; every caller supplies a fixed account role.
    // Merchant record IDs must never be interpreted as AppUsers IDs.
    public static class AccountAdministration
    {
        private const string EditView="~/Areas/Admin/Views/Shared/AccountEdit.cshtml";
        private const string DetailsView="~/Areas/Admin/Views/Shared/AccountDetails.cshtml";
        private const string DeleteView="~/Areas/Admin/Views/Shared/AccountDelete.cshtml";
        private static void Prepare(Controller controller,int role)
        {controller.ViewData["AccountListAction"]=role==4?"SupervisorsList":"GetEndUser";controller.ViewData["AccountEditAction"]=role==4?"Edit":"EndUserEdit";controller.ViewData["AccountDeleteAction"]=role==4?"Delete":"EndUserDelete";controller.ViewData["AccountGroup"]=role==4?Labels.WorkspaceSupervisors:Labels.WorkspaceUsers;}
        private static AppUsers Find(AswaknaContext db,int id,int role)=>db.AppUsers.FirstOrDefault(u=>u.Id==id && u.RoleId==role);
        public static IActionResult Edit(Controller controller,AswaknaContext db,int id,int role)
        {
            var user=Find(db,id,role);if(user==null)return controller.NotFound();Prepare(controller,role);
            return controller.View(EditView,new AccountEditViewModel{Id=user.Id,UserName=user.UserName,RealName=user.RealName,Email=user.Email,Phone=user.Phone,Address=user.Address,State=user.State==true});
        }
        public static IActionResult Edit(Controller controller,AswaknaContext db,int id,int role,AccountEditViewModel model)
        {
            if(id!=model.Id)return controller.BadRequest();var user=Find(db,id,role);if(user==null)return controller.NotFound();Prepare(controller,role);
            if(!controller.ModelState.IsValid)return controller.View(EditView,model);
            try
            {
                using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                var name=model.UserName.Trim();
                if(db.AppUsers.Any(u=>u.Id!=id && u.UserName==name)){controller.ModelState.AddModelError(nameof(model.UserName),ValidationMessages.PortalDuplicateUser);return controller.View(EditView,model);}
                // Update only profile fields. Role, credentials and merchant/subscription data stay server-owned.
                user.UserName=name;user.RealName=model.RealName?.Trim();user.Email=model.Email.Trim();user.Phone=model.Phone.Trim();user.Address=model.Address?.Trim();user.State=model.State;
                db.SaveChanges();transaction.Commit();controller.TempData["AccountMessage"]=Messages.SavedSuccessfully;
                return controller.RedirectToAction(role==4?"Details":"EndUserDetails",new{id});
            }
            catch(Exception){controller.ModelState.AddModelError(string.Empty,Messages.SaveFailed);return controller.View(EditView,model);}
        }
        public static IActionResult Details(Controller controller,AswaknaContext db,int id,int role,bool deleting=false)
        {var user=Find(db,id,role);if(user==null)return controller.NotFound();Prepare(controller,role);return controller.View(deleting?DeleteView:DetailsView,user);}
        public static IActionResult Delete(Controller controller,AswaknaContext db,int id,int role)
        {
            var user=Find(db,id,role);if(user==null)return controller.NotFound();Prepare(controller,role);
            try{db.AppUsers.Remove(user);db.SaveChanges();controller.TempData["AccountMessage"]=Messages.AccountDeleted;return controller.RedirectToAction(role==4?"SupervisorsList":"GetEndUser");}
            catch(Exception){db.Entry(user).State=Microsoft.EntityFrameworkCore.EntityState.Unchanged;controller.ModelState.AddModelError(string.Empty,Messages.AccountDeleteFailed);return controller.View(DeleteView,user);}
        }
    }
}
