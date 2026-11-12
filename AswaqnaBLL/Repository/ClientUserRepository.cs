using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class ClientUserRepository : IClientUserRepository
    {
        private readonly AswaknaContext db;
        public ClientUserRepository(AswaknaContext db) { this.db = db; }
        public ClientUserContext Resolve(int userId, bool admin = false, int? clientId = null)
        {
            if(admin)
            {
                var company = db.Clients.AsNoTracking().Include(c => c.User).FirstOrDefault(c => c.Id == clientId && !c.DeleteState);
                return company == null ? null : new ClientUserContext { UserId = userId, Client = company, IsAdmin = true };
            }
            var owner = db.Clients.AsNoTracking().Include(c => c.User).FirstOrDefault(c => c.UserId == userId && !c.DeleteState);
            if(owner != null) return new ClientUserContext { UserId = userId, Client = owner, IsOwner = true };
            var member = Query().FirstOrDefault(m => m.UserId == userId);
            if(member == null || !member.State || member.User.State != true || member.User.RoleId != 5
                || !new ClientSubscriptionRepository(db).IsMemberAllowed(member.ClientId,member.Id) || !member.ClientUserRole.State || member.Client.DeleteState || member.Client.User.State != true) return null;
            return new ClientUserContext { UserId = userId, Client = member.Client, Member = member };
        }
        private IQueryable<ClientUsers> Query()
        { return db.ClientUsers.AsNoTracking().Include(m => m.User).Include(m => m.ClientUserRole).Include(m => m.Client).ThenInclude(c => c.User); }
        public IEnumerable<ClientUsers> List(int clientId) { return Query().Where(m => m.ClientId == clientId).OrderBy(m => m.Id).ToList(); }
        public ClientUsers Find(int id) { return Query().FirstOrDefault(m => m.Id == id); }
        public bool CanAssign(ClientUserContext actor, ClientUserRole role)
        {
            return role != null && role.State && actor != null && actor.CanManageUsers &&
                ((actor.IsOwner || actor.IsAdmin) ||
                ((!role.CanManageUsers || actor.Member.ClientUserRole.CanManageUsers) &&
                 (!role.CanManageOrders || actor.Member.ClientUserRole.CanManageOrders) &&
                 (!role.CanManageDocuments || actor.Member.ClientUserRole.CanManageDocuments) &&
                 (!role.CanManagePromotions || actor.Member.ClientUserRole.CanManagePromotions) &&
                 (!role.CanManageInterests || actor.Member.ClientUserRole.CanManageInterests)));
        }
        private void AuthorizeTarget(ClientUserContext actor, ClientUsers target)
        {
            if(actor == null || !actor.CanManageUsers || target == null || target.ClientId != actor.Client.Id || target.UserId == actor.UserId)
                throw new ValidationException(ValidationMessages.TeamAccessDenied);
            if(!actor.IsOwner && !actor.IsAdmin && !CanAssign(actor, target.ClientUserRole))
                throw new ValidationException(ValidationMessages.TeamAccessDenied);
        }
        public void Add(ClientUserContext actor, ClientUserViewModel model)
        {
            if(actor == null || !actor.CanManageUsers || model.ClientId != actor.Client.Id) throw new ValidationException(ValidationMessages.TeamAccessDenied);
            var role = db.ClientUserRoles.AsNoTracking().FirstOrDefault(r => r.Id == model.ClientUserRoleId);
            if(!CanAssign(actor,role)) throw new ValidationException(ValidationMessages.TeamRoleInvalid);
            if(string.IsNullOrEmpty(model.NewPassword) || model.NewPassword.Length < 8 || model.NewPassword.Length > 100) throw new ValidationException(ValidationMessages.TeamPasswordLength);
            var name = model.UserName.Trim(); var normalized = name.ToUpperInvariant();
            using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
            new ClientSubscriptionRepository(db).CheckTeamCapacity(actor.Client.Id,model.State);
            if(db.AppUsers.Any(u => u.UserName.ToUpper() == normalized) || db.ClientUsers.Any(m => m.NormalizedUserName == normalized))
                throw new ValidationException(ValidationMessages.TeamUserDuplicate);
            var user = new AppUsers { UserName = name, RealName = model.RealName, Email = model.Email.Trim(), Phone = model.Phone.Trim(),
                Password = Guid.NewGuid().ToString("N"), ConfirmPassword = null, RoleId = 5, State = model.State, SubscrDate = DateTime.UtcNow.Date };
            user.PasswordHash = new PasswordHasher<AppUsers>().HashPassword(user,model.NewPassword);
            var member = new ClientUsers { ClientId = actor.Client.Id, User = user, ClientUserRoleId = role.Id,
                NormalizedUserName = normalized, State = model.State, SessionVersion = 1, CreatedByUserId = actor.UserId, CreatedOn = DateTime.UtcNow };
            db.ClientUsers.Add(member); db.SaveChanges(); transaction.Commit();
        }
        public void Update(ClientUserContext actor, ClientUserViewModel model, byte[] rowVersion)
        {
            var target = Find(model.Id); AuthorizeTarget(actor,target);
            if(model.ClientId != target.ClientId) throw new ValidationException(ValidationMessages.TeamAccessDenied);
            var role = db.ClientUserRoles.AsNoTracking().FirstOrDefault(r => r.Id == model.ClientUserRoleId);
            if(!CanAssign(actor,role)) throw new ValidationException(ValidationMessages.TeamRoleInvalid);
            using var transaction = db.Database.BeginTransaction();
            var member = db.ClientUsers.Include(m => m.User).Single(m => m.Id == model.Id);
            new ClientSubscriptionRepository(db).CheckTeamCapacity(actor.Client.Id,model.State && (!member.State || member.User.State!=true));
            db.Entry(member).Property(m => m.RowVersion).OriginalValue = rowVersion;
            member.ClientUserRoleId = role.Id; member.User.RealName = model.RealName; member.User.Email = model.Email.Trim(); member.User.Phone = model.Phone.Trim();
            if(member.State != model.State || !string.IsNullOrEmpty(model.NewPassword)) member.SessionVersion++;
            member.State = model.State; member.User.State = model.State;
            if(!string.IsNullOrEmpty(model.NewPassword)) member.User.PasswordHash = new PasswordHasher<AppUsers>().HashPassword(member.User,model.NewPassword);
            member.UpdatedByUserId = actor.UserId; member.UpdatedOn = DateTime.UtcNow;
            db.SaveChanges(); transaction.Commit();
        }
        public void Deactivate(ClientUserContext actor,int id,byte[] rowVersion)
        {
            var target = Find(id); AuthorizeTarget(actor,target);
            using var transaction = db.Database.BeginTransaction();
            var member = db.ClientUsers.Include(m => m.User).Single(m => m.Id == id);
            db.Entry(member).Property(m => m.RowVersion).OriginalValue = rowVersion;
            member.State = false; member.User.State = false; member.SessionVersion++; member.UpdatedByUserId = actor.UserId; member.UpdatedOn = DateTime.UtcNow;
            db.SaveChanges(); transaction.Commit();
        }
    }
}
