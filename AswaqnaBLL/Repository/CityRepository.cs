using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
   public class CityRepository : IRepository<Cites>
    {
        private readonly AswaknaContext db;
        public CityRepository(AswaknaContext _db)
        {
            this.db = _db;
        }

        public void Add(Cites entity)
        {
            db.Cites.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Cites cites = db.Cites.Find(id);
            if (cites!=null)
            {
                db.Cites.Remove(cites);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Cites Find(int ID)
        {
            Cites cites = db.Cites.Where(Q => Q.Id == ID).FirstOrDefault();
            return cites;
        }

        public List<Cites> FindList(int ID)
        {
           List<Cites> cites = db.Cites.Where(Q => Q.Governorates.Id == ID).ToList();
            return cites;

        }

        public IEnumerable<Cites> List()
        {
            return db.Cites.ToList();

        }

        public int MaxId()
        {
            return db.Cites.Max().Id;
        }

        public void Update(Cites entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
