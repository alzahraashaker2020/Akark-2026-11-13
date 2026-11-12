using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class OfferRepository : IRepository<Offers>,IOffers
    {
        private readonly AswaknaContext db;

        public OfferRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Offers entity)
        {
            db.Offers.Add(entity);
            db.SaveChanges();
        }

        public Offers checkClientOffer(int clientID, int ProductID)
        {
            try
            {
                var offer = db.Offers.FirstOrDefault(o=>o.ClientId==clientID&&o.ProdOrServId==ProductID);
                return offer;
            }catch(Exception ex)
            {
                return null;
            }

        }

        public void Delete(int id)
        {
            Offers offer = db.Offers.Find(id);
            if (offer != null)
            {
                db.Offers.Remove(offer);
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Offers Find(int ID)
        {
            Offers offer = db.Offers.Where(o=>o.Id==ID)
                .Include(e=>e.ProdOrServ)
                .Include(a=>a.Client)
                   .ThenInclude(u=>u.User)
                .FirstOrDefault();

            return offer;
        }

        public List<Offers> FindList(int ID)
        {
            List<Offers> OfferList = db.Offers.Where(o => o.ClientId == ID)
                                   .Include(n => n.Client)
                                   .Include(p => p.ProdOrServ)
                                   .ToList();
            return OfferList;
        }

        public IEnumerable<Offers> List()
        {
            return db.Offers
                .Include(n => n.Client)
                   .ThenInclude(u=>u.User)
                .Include(p=>p.ProdOrServ);
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Offers entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
