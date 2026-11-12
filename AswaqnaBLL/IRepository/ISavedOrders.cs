using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
    public interface ISavedOrders
    {

        IEnumerable<SavedOrder> MySavedOrders(int UserID);
    
        void Add(SavedOrder entity);

        public void Unsave(int OrderID, int UserID);
    }
}
