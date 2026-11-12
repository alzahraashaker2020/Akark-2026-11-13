using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class ProductFieldRepository : IProductField //IRepository<ProductFields>
    {
        private readonly AswaknaContext db;

        public ProductFieldRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(ProductFields entity)
        {
            db.ProductFields.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            ProductFields productField = db.ProductFields.Find(id);
            if (productField != null)
            {
                db.ProductFields.Remove(productField);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public ProductFields Find(int ID)
        {
            try
            {
                ProductFields productField = db.ProductFields.Where(c => c.Id == ID)
                        .Include("Field")
                        .Include("ProdOrServ")
                        .FirstOrDefault();
                return productField;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<ProductFields> FindList(int ID)
        {
            try
            {
                List<ProductFields> productFieldList = db.ProductFields.Where(c => c.ProdOrServId == ID)
                        .Include("Field")
                        .Include("ProdOrServ")
                        .ToList();
                return productFieldList;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<ProductFields> GetProductFieldsByProductID(int id)
        {
            return db.ProductFields.Where(o => o.ProdOrServId == id).ToList();
        }

        public IEnumerable<ProductFields> List()
        {
            return db.ProductFields.Include(n => n.Field).Include(n=>n.ProdOrServ);
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(ProductFields entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
