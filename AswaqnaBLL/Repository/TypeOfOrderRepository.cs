using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class TypeOfOrderRepository : IRepository<TypeOfOrder>
    {

        private readonly AswaknaContext db;
        public TypeOfOrderRepository(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(TypeOfOrder entity)
        {
            db.TypeOfOrders.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            TypeOfOrder typeOfOrder = db.TypeOfOrders.Find(id);
            db.TypeOfOrders.Remove(typeOfOrder);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public TypeOfOrder Find(int ID)
        {
            TypeOfOrder typeOfOrder = db.TypeOfOrders.Where(Q => Q.Id == ID).FirstOrDefault();
            return typeOfOrder;
        }

        public List<TypeOfOrder> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<TypeOfOrder> List()
        {
            return db.TypeOfOrders.ToList();
        }

        public int MaxId()
        {
            return db.TypeOfOrders.Max().Id;
        }

        public void Update(TypeOfOrder entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
