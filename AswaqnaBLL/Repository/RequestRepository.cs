using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class RequestRepository : IRepository<Requests>
    {
        private readonly AswaknaContext db;

        public RequestRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Requests entity)
        {
            db.Requests.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Requests requests = db.Requests.Find(id);
            db.Requests.Remove(requests);
            db.SaveChanges();

        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Requests Find(int ID)
        {
            Requests Request = db.Requests.Where(r => r.Id == ID)
                .Include(u => u.User)
                .Include(r => r.RequestDetails)
                   .ThenInclude(p => p.ProdOrServ)
                .Include(r => r.RequestDetails)
                    .ThenInclude(c => c.Client)
                    .ThenInclude(u => u.User)

                .FirstOrDefault();
            return Request;
        }

        public List<Requests> FindList(int ID)
        {
            List<Requests> RequestList = db.Requests.Where(p => p.UserId == ID)
                           .Include(u => u.User).Include(d => d.RequestDetails).ToList();
            return RequestList;
        }

        public IEnumerable<Requests> List()
        {
            return db.Requests.Include(u => u.User)
                            .Include(r => r.RequestDetails)
                            .ThenInclude(c => c.Client)
                            .ThenInclude(u => u.User);
        }

        public int MaxId()
        {
            int ID = 1;
            try
            {
                int MaxID = db.Requests.Max(o => o.Id);
                ID = MaxID + 1;
                return ID;

            }catch(Exception ex)
            {
                return ID;
            }
        }

        public void Update(Requests entity)
        {
            db.Entry(entity).State = EntityState.Modified;

            db.SaveChanges();
            //var request = db.Requests.Attach(entity);
            //request.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            //db.SaveChanges();
        }
    }
}
