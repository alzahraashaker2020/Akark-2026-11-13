using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class SubscriptionRepository : IRepository<Subscription>
    {
        private readonly AswaknaContext db;
        public SubscriptionRepository(AswaknaContext _db)
        {
           this.db = _db;
        }
        public void Add(Subscription entity)
        {
            db.Subscriptions.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Subscription subscription = db.Subscriptions.Find(id);
            db.Subscriptions.Remove(subscription);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Subscription Find(int ID)
        {
            Subscription subscription = db.Subscriptions.Where(Q => Q.Id == ID).FirstOrDefault();
            return subscription;
        }

        public List<Subscription> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Subscription> List()
        {
            return db.Subscriptions.ToList();
        }

        public int MaxId()
        {
            return db.Subscriptions.Max().Id;
        }

        public void Update(Subscription entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
