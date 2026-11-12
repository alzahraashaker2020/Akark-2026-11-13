using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class RatingRepository : IRepository<Rating>,IRatingRepository
    {
        private readonly AswaknaContext db;
        public RatingRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Rating entity)
        {
            db.Ratings.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Rating Find(int ID)
        {
            try
            {
                Rating rating = db.Ratings.Find(ID);
                return rating;
            }catch(Exception ex)
            {
                return null;
            }

        }

        public List<Rating> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public Rating GetRatingRow(int ClientID, int ProductID)
        {
            try
            {
                Rating _Rating = db.Ratings.First(o=>o.ClientID==ClientID && o.ProductOrServeID==ProductID);

                return _Rating;
             }
            catch (Exception ex) {
                return null;
            }
         
        }

        public IEnumerable<Rating> List()
        {
            throw new NotImplementedException();
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Rating entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }


}
