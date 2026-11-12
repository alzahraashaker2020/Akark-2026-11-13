using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace AswaqnaBLL.Repository
{
    public class ClientTypeDocumentRepository : IRepository<ClientTypeDocument>
    {
        private readonly AswaknaContext db;
        public ClientTypeDocumentRepository(AswaknaContext db) { this.db = db; }
        public IEnumerable<ClientTypeDocument> List()
        { return db.ClientTypeDocuments.Include(c => c.ClientType).Include(c => c.DocumentType).OrderBy(c => c.Id).ToList(); }
        public ClientTypeDocument Find(int ID)
        { return db.ClientTypeDocuments.Include(c => c.ClientType).Include(c => c.DocumentType).FirstOrDefault(c => c.Id == ID); }
        public List<ClientTypeDocument> FindList(int ID)
        { return db.ClientTypeDocuments.Include(c => c.ClientType).Include(c => c.DocumentType).Where(c => c.ClientTypeId == ID).OrderBy(c => c.Id).ToList(); }
        public int MaxId() { return db.ClientTypeDocuments.Select(c => (int?)c.Id).Max() ?? 0; }
        public void Add(ClientTypeDocument entity) { db.ClientTypeDocuments.Add(entity); db.SaveChanges(); }
        public void Update(ClientTypeDocument entity) { db.Entry(entity).State = EntityState.Modified; db.SaveChanges(); }
        public void Delete(int id)
        { var item = Find(id); if (item == null) return; item.State = false; db.SaveChanges(); }
        public void DeleteList(int id) { Delete(id); }
    }
}
