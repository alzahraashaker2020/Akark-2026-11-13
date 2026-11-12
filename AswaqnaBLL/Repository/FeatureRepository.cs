using AswaqnaDAL.Models;
using AswaqnaBLL.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class FeatureRepository : IRepository<Features>
    {
        private readonly AswaknaContext db;

        public FeatureRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Features entity)
        {
            db.Features.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Features feature = db.Features.Find(id);
            if (feature != null)
            {
                db.Features.Remove(feature);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Features Find(int ID)
        {
            Features feature = db.Features.Where(c => c.Id == ID)
                        .FirstOrDefault();
            return feature;
        }

        public List<Features> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Features> List()
        {
            return db.Features;
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Features entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
