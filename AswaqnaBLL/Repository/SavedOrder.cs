using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class SavedOrder : ISavedOrders
    {
        private readonly AswaknaContext db;
        public SavedOrder(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(AswaqnaDAL.Models.SavedOrder entity)
        {
           
            db.SavedOrders.Add(entity);
            db.SaveChanges();
        }               
        public void Unsave(int OrderID,int UserID)
        {
            var savedorder = db.SavedOrders.Where(a => a.OrderId == OrderID && a.UserId == UserID).ToList();
            if(savedorder.Count==0)return;
            db.SavedOrders.RemoveRange(savedorder);
            db.SaveChanges();
        }
        public IEnumerable<AswaqnaDAL.Models.SavedOrder> MySavedOrders(int UserID)
        {
            var visible = new ClientSubscriptionRepository(db).VisibleOrders().Select(o => o.Id);
            var UserSavedOrders = db.SavedOrders.AsNoTracking().Where(a => a.UserId == UserID && visible.Contains(a.OrderId)).OrderByDescending(a=>a.savedon).ThenByDescending(a=>a.ID).
                Include(o => o.Order).ThenInclude(a => a.TypeOfOrder);
               
            return UserSavedOrders;
        }

    
    }
}
