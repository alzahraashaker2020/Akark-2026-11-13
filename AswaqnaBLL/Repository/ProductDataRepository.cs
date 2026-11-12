using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class ProductDataRepository : IRepository<ProductData> , IProductDataRepository
    {
        private readonly AswaknaContext db;

        public ProductDataRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(ProductData entity)
        {
            db.ProductData.Add(entity);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
           List<ProductData> productList = db.ProductData.Where(p=>p.ProdOrServId == id).ToList();
           foreach (var product in productList)
            {
                db.ProductData.Remove(product);
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            ProductData prod = db.ProductData.Find(id);
            db.Remove(prod);
            db.SaveChanges();
        }

        public ProductData Find(int ID)
        {
            try
            {
                ProductData productData = db.ProductData.Where(c => c.Id == ID)
                        .Include(p=>p.ProdOrServ)
                        .Include(f=>f.ProductField)
                          .ThenInclude(f=>f.Field)
                        .FirstOrDefault();
                return productData;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<ProductData> FindList(int ID)
        {
            List<ProductData> ProductDataList = db.ProductData.Where(p=>p.ClientId == ID)
                        .Include(p=>p.ProductField)
                           .ThenInclude(f=>f.Field)
                        .Include("ProdOrServ").ToList();
            return ProductDataList;
        }

        public IEnumerable<ProductData> List()
        {
            return db.ProductData
                     .Include(p=>p.ProdOrServ)
                       .ThenInclude(c=>c.Category)
                     .Include(f=>f.ProductField)
                       .ThenInclude(f => f.Field)
                     .Include(c=>c.Client);
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(ProductData entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }

        public List<ProductData> FindProductsByServID_ClientID_FieldID(int ProdID, int ClientID, int FieldID)
        {
            try
            {
                var ProdData = db.ProductData.Where(o => o.ProdOrServId == ProdID && o.ClientId == ClientID && o.ProductFieldId == FieldID);
                return ProdData.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ProductData> FindProductsByServID_ClientID(int ProdID, int ClientID)
        {
            try
            {
                var ProdData = db.ProductData.Where(o => o.ProdOrServId == ProdID && o.ClientId == ClientID)
                              .Include(f => f.ProductField)
                                 .ThenInclude(f => f.Field);
                return ProdData.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
