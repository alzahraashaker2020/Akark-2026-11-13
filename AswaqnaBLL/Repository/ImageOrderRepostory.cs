using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class ImageOrderRepostory : IRepository<ImageOrder>
    {
        private readonly AswaknaContext db;
        public ImageOrderRepostory(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(ImageOrder entity)
        {
            db.ImageOrder.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            ImageOrder imageOrder = db.ImageOrder.Find(id);
            db.ImageOrder.Remove(imageOrder);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            // حذف كل صور الاوردر 
            List<ImageOrder> imageOrders = db.ImageOrder.Where(Q => Q.Orders.Id == id).ToList();
            foreach (var item in imageOrders)
            {
                db.ImageOrder.Remove(item);
                db.SaveChanges();
            }
        }

        public ImageOrder Find(int ID)
        {
            ImageOrder imageOrder = db.ImageOrder.Where(Q => Q.Id == ID).FirstOrDefault();
            return imageOrder;
        }

        public List<ImageOrder> FindList(int ID)
        {
            List<ImageOrder> imageOrders = db.ImageOrder.Where(Q => Q.Orders.Id == ID).ToList();
            return imageOrders;
        }

        public IEnumerable<ImageOrder> List()
        {
            return db.ImageOrder.ToList();
        }

        public int MaxId()
        {
            return db.ImageOrder.Max().Id+ 1;
        }

        public void Update(ImageOrder entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
