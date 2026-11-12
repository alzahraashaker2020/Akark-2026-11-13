using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class CategoryRepository :IRepository<Categories>
    {
        private readonly AswaknaContext db;

        public CategoryRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Categories entity)
        {
            db.Categories.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Categories category = db.Categories.Find(id);
            if (category != null)
            {
                db.Categories.Remove(category);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Categories Find(int ID)
        {
            Categories category = db.Categories.Where(c => c.Id==ID)
                    .Include("Industry")
                    .FirstOrDefault();
            return category;

        }

        public List<Categories> FindList(int ID)
        {
            List<Categories> Categories = db.Categories.Where(c => c.IndustryId == ID)
                .Include("Industry")
                .ToList();
            return Categories;
        }

        public IEnumerable<Categories> List()
        {
            return db.Categories.Include(n=>n.Industry);
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Categories entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }

    }
}
