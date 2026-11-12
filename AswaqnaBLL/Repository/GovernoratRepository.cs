using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
   public class GovernoratRepository : IRepository<Governorates>
    {
        private readonly AswaknaContext db;
        public GovernoratRepository(AswaknaContext _db)
        {
            this.db = _db;
        }

        public void Add(Governorates entity)
        {
            db.Governorates.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Governorates governorates = db.Governorates.Find(id);
            if (governorates!=null)
            {
                db.Governorates.Remove(governorates);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Governorates Find(int ID)
        {
            Governorates governorates = db.Governorates.Where(Q => Q.Id == ID).FirstOrDefault();
            return governorates;
        }

        public List<Governorates> FindList(int ID)
        {
            List<Governorates> governorates = db.Governorates.Where(Q => Q.Country.Id == ID).ToList();
            return governorates;
        }

        public IEnumerable<Governorates> List()
        {
            return db.Governorates.ToList();
        }

        public int MaxId()
        {
            return db.Governorates.Max().Id;
        }

        public void Update(Governorates entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
