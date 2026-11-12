using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class SubscriptiontypeRepository : IRepository<Subscriptiontype>
    {
        private readonly AswaknaContext db;
        public SubscriptiontypeRepository(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(Subscriptiontype entity)
        {
            db.Subscriptiontypes.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Subscriptiontype subscriptiontype = db.Subscriptiontypes.Find(id);
            db.Subscriptiontypes.Remove(subscriptiontype);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Subscriptiontype Find(int ID)
        {
            Subscriptiontype subscriptiontype = db.Subscriptiontypes.Where(Q => Q.Id == ID).FirstOrDefault();
            return subscriptiontype;
        }

        public List<Subscriptiontype> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Subscriptiontype> List()
        {
            return db.Subscriptiontypes.ToList();
        }

        public int MaxId()
        {
            return db.Subscriptiontypes.Max().Id;
        }

        public void Update(Subscriptiontype entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
