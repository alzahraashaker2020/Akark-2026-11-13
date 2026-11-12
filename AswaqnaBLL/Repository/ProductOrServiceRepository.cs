using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public class ProductOrServiceRepository : IRepository<ProductsOrServices>
    {
        private readonly AswaknaContext db;

        public ProductOrServiceRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(ProductsOrServices entity)
        {
            db.ProductsOrServices.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            ProductsOrServices prodOrServ = db.ProductsOrServices.Find(id);
            if (prodOrServ != null)
            {
                db.ProductsOrServices.Remove(prodOrServ);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public ProductsOrServices Find(int ID)
        {
            try
            {
                ProductsOrServices prodOrServ = db.ProductsOrServices.Include(c=>c.Category)
                    .FirstOrDefault(c => c.Id == ID);
                
                return prodOrServ;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<ProductsOrServices> FindList(int ID)
        {
            try
            {
                List<ProductsOrServices> prodOrServList = db.ProductsOrServices.Where(c => c.CategoryId == ID)
                        .Include("Category").ToList();
                        
                return prodOrServList;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public IEnumerable<ProductsOrServices> List()
        {
            return db.ProductsOrServices.Include(n => n.Category);
        }

        public int MaxId()
        {
            if (!db.ProductsOrServices.Any())
            {
                return 0;
            }
            return db.ProductsOrServices.Max(p => p.Id);
        }

        public void Update(ProductsOrServices entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
