using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class UserRepository : IRepository<AppUsers>,IUser
    {
        private readonly AswaknaContext db;

        public UserRepository(AswaknaContext db)
        {
            this.db = db;
        }

        public void Add(AppUsers entity)
        {
            db.AppUsers.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            AppUsers user = db.AppUsers.Find(id);
            if (user != null)
            {
                db.AppUsers.Remove(user);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public AppUsers Find(int ID)
        {
            AppUsers user = db.AppUsers.Where(c => c.Id == ID)
                       .Include(i => i.Role)
                       .FirstOrDefault();
            return user;
        }

        public List<AppUsers> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IList<AppUsers> GetUsersByRolID(int RolId)
        {
            try
            {
                var users = db.AppUsers.Where(o => o.RoleId == RolId).ToList();
                return users;

            }catch(Exception ex)
            {
                return null;
            }

        }

        public IEnumerable<AppUsers> List()
        {
            var users = db.AppUsers.Include(n => n.Role);
            return users;
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(AppUsers entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
