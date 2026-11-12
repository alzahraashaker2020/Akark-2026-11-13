using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class ClientRepository : IRepository<Clients>,IClientRepository
    {
        private readonly AswaknaContext db;

        public ClientRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Clients entity)
        {
            db.Clients.AddAsync(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Clients client = db.Clients.Find(id);
            if (client != null)
            {
                client.DeleteState = true;
                db.SaveChanges();
            }
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Clients Find(int ID)
        {
            try
            {
                Clients client = db.Clients.Where(c => c.Id == ID)
                        .Include(c => c.ClientType)
                        .Include(i=>i.Industry)
                        .Include(u => u.User)
                        .Include(o=>o.Offers).ThenInclude(p=>p.ProdOrServ)
                        .FirstOrDefault();
                return client;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public Clients FindByUserId(int ID)
        {
            Clients client = db.Clients.Where(c => c.UserId == ID)
                        .Include(c => c.ClientType)
                        .Include(i => i.Industry)
                        .Include(u => u.User)
                        .Include(o => o.Offers).ThenInclude(p => p.ProdOrServ)
                        .FirstOrDefault();
            return client;
        }

        public List<Clients> FindList(int ID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Clients> List()
        {
            var clients = db.Clients.Include(c => c.ClientType).Include(n => n.Industry)
                                    .Include(u => u.User)
                                    .Include(o => o.Offers).Include(o=>o.Maintenances);
            return clients;
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(Clients entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();

        }
    }
}
