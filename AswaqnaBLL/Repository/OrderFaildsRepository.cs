using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
   public  class OrderFaildsRepository :IRepository<FaildsOrder>
    {
        private readonly AswaknaContext db;
        public OrderFaildsRepository(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(FaildsOrder entity)
        {
            db.FaildsOrders.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            FaildsOrder faildsOrder =
                db.FaildsOrders.Find(id);
            if (faildsOrder != null)
            {
                db.FaildsOrders.Remove(faildsOrder);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            // حذف كل فيلدز الاوردر 
            List<FaildsOrder> imageOrders = db.FaildsOrders.Where(Q => Q.OrderId == id).ToList();
            foreach (var item in imageOrders)
            {
                db.FaildsOrders.Remove(item);
                db.SaveChanges();
            }
        }

        public FaildsOrder Find(int ID)
        {
            FaildsOrder faildsOrder = db.FaildsOrders.Where(Q => Q.Id == ID).FirstOrDefault();
            return faildsOrder;
        }

        public List<FaildsOrder> FindList(int ID)
        {
            List<FaildsOrder> faildsOrders = db.FaildsOrders.Where(Q => Q.OrderId == ID).ToList();
            return faildsOrders;
        }

        public IEnumerable<FaildsOrder> List()
        {
            return db.FaildsOrders.ToList();
        }

        public int MaxId()
        {
            return db.FaildsOrders.Max().Id;
        }

        public void Update(FaildsOrder entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
