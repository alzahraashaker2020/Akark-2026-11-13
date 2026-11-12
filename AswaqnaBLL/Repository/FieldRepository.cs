using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class FieldRepository : IRepository<Fields>
    {
        private readonly AswaknaContext db;

        public FieldRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Fields entity)
        {
            db.Fields.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Fields field = db.Fields.Find(id);
            if (field != null)
            {
                db.Fields.Remove(field);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Fields Find(int ID)
        {
            try
            {
                Fields field = db.Fields.Find(ID);
                return field;
            }
            catch (Exception )
            {
                return null;
            }
        }

        public List<Fields> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Fields> List()
        {
            return db.Fields;
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Fields entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
