using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class FeatureClientRepository : IRepository<FeaturesClients>
    {
        private readonly AswaknaContext db;

        public FeatureClientRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(FeaturesClients entity)
        {
            db.FeaturesClients.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            FeaturesClients FeatureClient = db.FeaturesClients.Find(id);
            if (FeatureClient != null)
            {
                db.FeaturesClients.Remove(FeatureClient);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public FeaturesClients Find(int ID)
        {
            FeaturesClients FeatureClient = db.FeaturesClients.Where(c => c.Id == ID)
                            .Include(c=>c.Client)
                            .Include(f=>f.Feature) 
                            .FirstOrDefault();
            return FeatureClient;
        }

        public List<FeaturesClients> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<FeaturesClients> List()
        {
            return db.FeaturesClients.Include(c => c.Client)
                             .ThenInclude(u=>u.User)
                         .Include(f => f.Feature);
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(FeaturesClients entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
