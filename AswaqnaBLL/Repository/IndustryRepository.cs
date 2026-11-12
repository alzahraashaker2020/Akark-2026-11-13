using System;
using System.Collections.Generic;
using System.Text;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class IndustryRepository :IRepository<Industries>
    {
        private readonly AswaknaContext db;

        public IndustryRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Industries entity)
        {
            db.Industries.Add(entity);
            db.SaveChanges();
            
        }

        public void Delete(int id)
        {
            Industries indusrty = db.Industries.Find(id);
            if (indusrty != null)
            {
                db.Industries.Remove(indusrty);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Industries Find(int ID)
        {
            try
            {
                Industries indusrty = db.Industries.Find(ID);
                return indusrty;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<Industries> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Industries> List()
        {
            return db.Industries;
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Industries entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
