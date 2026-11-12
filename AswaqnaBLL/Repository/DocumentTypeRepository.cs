using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace AswaqnaBLL.Repository
{
    public class DocumentTypeRepository : IRepository<DocumentType>
    {
        private readonly AswaknaContext db;
        public DocumentTypeRepository(AswaknaContext db) { this.db = db; }
        public IEnumerable<DocumentType> List() { return db.DocumentTypes.OrderBy(c => c.Id).ToList(); }
        public DocumentType Find(int ID) { return db.DocumentTypes.Find(ID); }
        public List<DocumentType> FindList(int ID) { return db.DocumentTypes.Where(c => c.Id == ID).ToList(); }
        public int MaxId() { return db.DocumentTypes.Select(c => (int?)c.Id).Max() ?? 0; }
        public void Add(DocumentType entity) { db.DocumentTypes.Add(entity); db.SaveChanges(); }
        public void Update(DocumentType entity) { db.DocumentTypes.Update(entity); db.SaveChanges(); }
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
