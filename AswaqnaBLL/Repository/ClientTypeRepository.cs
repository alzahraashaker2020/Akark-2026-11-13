using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace AswaqnaBLL.Repository
{
    public class ClientTypeRepository : IRepository<ClientType>
    {
        private readonly AswaknaContext db;
        public ClientTypeRepository(AswaknaContext db) { this.db = db; }
        public IEnumerable<ClientType> List() { return db.ClientTypes.OrderBy(c => c.Id).ToList(); }
        public ClientType Find(int ID) { return db.ClientTypes.Find(ID); }
        public List<ClientType> FindList(int ID) { return db.ClientTypes.Where(c => c.Id == ID).ToList(); }
        public int MaxId() { return db.ClientTypes.Select(c => (int?)c.Id).Max() ?? 0; }
        public void Add(ClientType entity) { db.ClientTypes.Add(entity); db.SaveChanges(); }
        public void Update(ClientType entity) { db.ClientTypes.Update(entity); db.SaveChanges(); }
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
