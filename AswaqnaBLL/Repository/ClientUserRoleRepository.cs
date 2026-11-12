using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace AswaqnaBLL.Repository
{
    public class ClientUserRoleRepository : IRepository<ClientUserRole>
    {
        private readonly AswaknaContext db;
        public ClientUserRoleRepository(AswaknaContext db) { this.db = db; }
        public IEnumerable<ClientUserRole> List() { return db.ClientUserRoles.OrderBy(c => c.Id).ToList(); }
        public ClientUserRole Find(int ID) { return db.ClientUserRoles.Find(ID); }
        public List<ClientUserRole> FindList(int ID) { return db.ClientUserRoles.Where(c => c.Id == ID).ToList(); }
        public int MaxId() { return db.ClientUserRoles.Select(c => (int?)c.Id).Max() ?? 0; }
        public void Add(ClientUserRole entity) { db.ClientUserRoles.Add(entity); db.SaveChanges(); }
        public void Update(ClientUserRole entity) { db.ClientUserRoles.Update(entity); db.SaveChanges(); }
        public void Delete(int id)
        {
            var entity = Find(id);
            if (entity == null) return;
            entity.State = false;
            db.SaveChanges();
        }
        public void DeleteList(int id) { Delete(id); }
    }
}
