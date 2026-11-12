using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
    public class RequestDetailsRepository : IRepository<RequestDetails>,IRequestDetailsRepository
    {
        private readonly AswaknaContext db;

        public RequestDetailsRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(RequestDetails entity)
        {
            db.RequestDetails.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            RequestDetails requestDetails = db.RequestDetails.Find(id);
            db.RequestDetails.Remove(requestDetails);
            db.SaveChanges();
        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public RequestDetails Find(int ID)
        {
            try
            {
                RequestDetails requestDetails = db.RequestDetails.Where(r=>r.Id==ID)
                    .Include(c => c.Client).ThenInclude(u=>u.User)
                    .Include(r => r.Request)
                        .ThenInclude(u => u.User)
                    .Include(p => p.ProdOrServ)
                    .FirstOrDefault();
                return requestDetails;
            }catch(Exception ex)
            {
                return null;
            }
            }

        public List<RequestDetails> FindList(int ID)
        {
            return db.RequestDetails.Where(o=>o.RequestId==ID)
                .Include(r => r.Request)
                   .ThenInclude(u => u.User)
                .Include(c=>c.Client)
                   .ThenInclude(u => u.User)
                .Include(p=>p.ProdOrServ)
                .ToList();
        }

        public List<RequestDetails> FindListByClientId(int ID)
        {
            List<RequestDetails> RequestDetailsList = db.RequestDetails.Where(p => p.ClientId == ID)
                         .Include(r => r.Request)
                            .ThenInclude(u => u.User)
                         .Include(c => c.Client)
                         .Include("ProdOrServ").ToList();
            return RequestDetailsList;
        }

        public IEnumerable<RequestDetails> List()
        {
            return db.RequestDetails.Include(r => r.Request)
                                      .ThenInclude(u => u.User);
        }

        public int MaxId()
        {
            throw new NotImplementedException();
        }

        public void Update(RequestDetails entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
