using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class FetureSubscriptionRepository : IRepository<FetureSubscription>
    {
        private readonly AswaknaContext db;
        public FetureSubscriptionRepository(AswaknaContext _db)
        {
            this.db = _db;
        }

        public void Add(FetureSubscription entity)
        {
            db.FetureSubscriptions.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            FetureSubscription fetureSubscription = db.FetureSubscriptions.Find(id);
            db.FetureSubscriptions.Remove(fetureSubscription);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public FetureSubscription Find(int ID)
        {
            FetureSubscription fetureSubscription = db.FetureSubscriptions.Where(Q => Q.Id == ID).FirstOrDefault();
            return fetureSubscription;
        }

        public List<FetureSubscription> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<FetureSubscription> List()
        {
            return db.FetureSubscriptions.ToList();
        }

        public int MaxId()
        {
           return db.FetureSubscriptions.Max().Id;
        }

        public void Update(FetureSubscription entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
