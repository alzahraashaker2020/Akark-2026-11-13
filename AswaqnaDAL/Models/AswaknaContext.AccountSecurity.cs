using System;
using System.Linq;
using AswaqnaDAL.Security;
using Microsoft.EntityFrameworkCore;
namespace AswaqnaDAL.Models
{
    public partial class AswaknaContext
    {
        private void PrepareAccountSecurity()
        {
            foreach(var entry in ChangeTracker.Entries<AppUsers>().Where(e=>e.State==EntityState.Added || e.State==EntityState.Modified).ToList())
            {
                var user=entry.Entity;
                var phoneChanged=entry.State==EntityState.Added || entry.Property(u=>u.Phone).OriginalValue!=user.Phone || entry.Property(u=>u.RoleId).OriginalValue!=user.RoleId;
                if(phoneChanged){
                    user.NormalizedPhone=PhoneLogin.Normalize(user.Phone);var scope=PhoneLogin.Scope(user.RoleId);
                    user.PhoneLoginKey=scope!=null && user.NormalizedPhone!=null?scope+":"+user.NormalizedPhone:null;
                    if(scope!=null && user.NormalizedPhone==null)throw new System.ComponentModel.DataAnnotations.ValidationException(AswaqnaDAL.Resources.ValidationMessages.MobileInvalid);
                    if(scope!=null && (AppUsers.AsNoTracking().Any(u=>u.Id!=user.Id && u.NormalizedPhone==user.NormalizedPhone && (scope=="user"?u.RoleId==3:u.RoleId==2||u.RoleId==5)) || ChangeTracker.Entries<AppUsers>().Any(e=>!ReferenceEquals(e.Entity,user) && e.State==EntityState.Added && PhoneLogin.Scope(e.Entity.RoleId)==scope && PhoneLogin.Normalize(e.Entity.Phone)==user.NormalizedPhone)))throw new System.ComponentModel.DataAnnotations.ValidationException(AswaqnaDAL.Resources.ValidationMessages.MobileDuplicate);
                }
                var hashChanged=entry.State==EntityState.Added || entry.Property(u=>u.PasswordHash).OriginalValue!=user.PasswordHash;
                var passwordChanged=entry.State==EntityState.Added || entry.Property(u=>u.Password).OriginalValue!=user.Password;
                if(string.IsNullOrEmpty(user.PasswordHash) && !string.IsNullOrEmpty(user.Password) && user.Password!=AccountSecurity.ClearedPassword)
                    AccountSecurity.SetPassword(user,user.Password);
                else if(passwordChanged && !hashChanged && !string.IsNullOrEmpty(user.Password) && user.Password!=AccountSecurity.ClearedPassword)
                    AccountSecurity.SetPassword(user,user.Password);
                if(!string.IsNullOrEmpty(user.PasswordHash)){user.Password=AccountSecurity.ClearedPassword;user.ConfirmPassword=null;}
                var rotate=entry.State==EntityState.Added || entry.Property(u=>u.PasswordHash).OriginalValue!=user.PasswordHash ||
                    entry.Property(u=>u.State).OriginalValue!=user.State || entry.Property(u=>u.RoleId).OriginalValue!=user.RoleId || entry.Property(u=>u.UserName).OriginalValue!=user.UserName || entry.Property(u=>u.Phone).OriginalValue!=user.Phone || entry.Property(u=>u.AdminPermissions).OriginalValue!=user.AdminPermissions || entry.Property(u=>u.IsPrimaryAdmin).OriginalValue!=user.IsPrimaryAdmin;
                if(rotate || string.IsNullOrEmpty(user.SecurityStamp))user.SecurityStamp=Guid.NewGuid().ToString("N");
            }
            ChangeTracker.DetectChanges();
        }
    }
}
