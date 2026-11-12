using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class OrderRepository : IRepository<Orders>
    {
        private readonly AswaknaContext db;
        public OrderRepository(AswaknaContext _db)
        {
            this.db = _db;
        }

        public void Add(Orders entity)
        {
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;
            new ClientSubscriptionRepository(db).PrepareListing(entity,true);
            db.Orders.Add(entity);

            db.SaveChanges();transaction?.Commit();
        }

        public void Delete(int id)
        {
            Orders orders = db.Orders.Find(id);
            db.Orders.Remove(orders);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            // حذف كل اوردارات مستخدم 
           List< Orders> orders = db.Orders.Where(Q => Q.AppUsers.Id == id).ToList();
            foreach (var item in orders)
            {
                db.Orders.Remove(item);
                db.SaveChanges();
            }
        }

        public Orders Find(int ID)
        {
            Orders orders = db.Orders.Where(Q => Q.Id == ID).Include(a=>a.AppUsers).FirstOrDefault();
            return orders;
        }
        public Orders Findbystate(int ID , bool state)
        {
            Orders orders = db.Orders.Where(Q => Q.Id == ID && Q.State==state).FirstOrDefault();
            return orders;
        }

        public List<Orders> FindList(int ID)
        {
            return db.Orders.Where(Q=>Q.AppUsers.Id==ID).ToList();
        }
        public List<Orders> FindListandState(int ID , bool state)
        {
            return db.Orders.Where(Q => Q.AppUsers.Id == ID && Q.State == state).ToList();
        }
        public IEnumerable<Orders> List()
        {
            return db.Orders.ToList();
        }

        public int MaxId()
        {
            return db.Orders.Max().Id;
        }

        public void Update(Orders entity)
        {
            using var transaction=db.Database.CurrentTransaction==null?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;
            new ClientSubscriptionRepository(db).PrepareListing(entity,false);
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();transaction?.Commit();
        }
    }
}
