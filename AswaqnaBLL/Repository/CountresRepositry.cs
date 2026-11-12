using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
   public class CountresRepositry : IRepository<Countres>
    {

        private readonly AswaknaContext db;
        public CountresRepositry(AswaknaContext _db)
        {
           this.db = _db;
        }
        public void Add(Countres entity)
        {
            db.Countres.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Countres countres = db.Countres.Find(id);
            if (countres!=null)
            {
                db.Countres.Remove(countres);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Countres Find(int ID)
        {
            Countres countres = db.Countres.Where(Q => Q.Id == ID).FirstOrDefault();
            return countres;
        }

        public List<Countres> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Countres> List()
        {
            return db.Countres.ToList();
        }

        public int MaxId()
        {
            return db.Countres.Max().Id;
        }

        public void Update(Countres entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
