using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
   public class AreaRepository : IRepository<Areaes>
    {
        private readonly AswaknaContext db;
        public AreaRepository(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(Areaes entity)
        {
            db.Areaes.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Areaes areaes =  
                db.Areaes.Find(id);
            if (areaes != null)
            {
                db.Areaes.Remove(areaes);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Areaes Find(int ID)
        {
            Areaes areaes = db.Areaes.Where(Q => Q.Id == ID).FirstOrDefault();
            return areaes;
        }

        public List<Areaes> FindList(int ID)
        {
           List<Areaes> areaes = db.Areaes.Where(Q => Q.City.Id == ID).ToList();
            return areaes;
        }

        public IEnumerable<Areaes> List()
        {
            return db.Areaes.ToList();
        }

        public int MaxId()
        {
            return db.Areaes.Max().Id;
        }

        public void Update(Areaes entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
