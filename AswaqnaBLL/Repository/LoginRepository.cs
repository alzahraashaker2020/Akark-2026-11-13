using Microsoft.EntityFrameworkCore;
using AswaqnaDAL.Models;
using AswaqnaDAL.Security;
using AswaqnaBLL.IRepository;
using System.Linq;
namespace AswaqnaBLL.Repository
{
    public class LoginRepository : ILoginRepository<AppUsers>
    {
        private readonly AswaknaContext db;
        public LoginRepository(AswaknaContext db){this.db=db;}
        public AppUsers Find(string UserName,string Password)
        {
            if(string.IsNullOrWhiteSpace(UserName) || string.IsNullOrEmpty(Password))return null;
            var user=db.AppUsers.Include(u=>u.Role).FirstOrDefault(u=>u.UserName==UserName);
            return Verify(user,Password);
        }
        public AppUsers FindByPhone(string phone,string password,string portal)
        {
            var number=PhoneLogin.Normalize(phone);if(number==null || string.IsNullOrEmpty(password) || (portal!="user" && portal!="merchant"))return null;
            var candidates=db.AppUsers.Include(u=>u.Role).Where(u=>u.NormalizedPhone==number && (portal=="user"?u.RoleId==3:u.RoleId==2||u.RoleId==5)).OrderBy(u=>u.Id).Take(2).ToList();
            if(candidates.Count!=1 || candidates[0].PhoneLoginKey!=portal+":"+number)return null;
            return Verify(candidates[0],password);
        }
        AppUsers Verify(AppUsers user,string Password)
        {
            if(user==null || (user.RoleId==5 && new ClientUserRepository(db).Resolve(user.Id)==null) || !AccountSecurity.Verify(user,Password))return null;
            if(string.IsNullOrEmpty(user.PasswordHash) || user.Password!=AccountSecurity.ClearedPassword || user.ConfirmPassword!=null)
            {if(string.IsNullOrEmpty(user.PasswordHash))AccountSecurity.SetPassword(user,Password);db.Entry(user).State=EntityState.Modified;db.SaveChanges();}
            return user;
        }
    }
}
