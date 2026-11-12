using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class CLientFeatSubscription : IRepository<CLientFeatureSubscription>
    {
        private readonly AswaknaContext db;
        public CLientFeatSubscription(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(CLientFeatureSubscription entity)
        {
            
        }


        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public CLientFeatureSubscription Find(int ID)
        {
            throw new NotImplementedException();
        }

        public List<CLientFeatureSubscription> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CLientFeatureSubscription> List()
        {
            throw new NotImplementedException();
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(CLientFeatureSubscription entity)
        {
            throw new NotImplementedException();
        }

  

        CLientFeatureSubscription IRepository<CLientFeatureSubscription>.Find(int ID)
        {
            throw new NotImplementedException();
        }

        List<CLientFeatureSubscription> IRepository<CLientFeatureSubscription>.FindList(int ID)
        {
            throw new NotImplementedException();
        }

        IEnumerable<CLientFeatureSubscription> IRepository<CLientFeatureSubscription>.List()
        {
            throw new NotImplementedException();
        }
    }
}
