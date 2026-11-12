using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AswaqnaBLL.Repository
{
    public partial class UserRequest1 : IUserRequest
    {

        private readonly AswaknaContext db;

        public UserRequest1(AswaknaContext _db)
        {
            this.db = _db;
        }
        public void Add(UserRequest entity)
        {
            db.UserRequests.Add(entity);
            db.SaveChanges();
        }

        public void Delete(UserRequest entity)
        {
            db.Remove(entity);
            db.SaveChanges();
        }

        public UserRequest Find(int ID)
        {
            return db.UserRequests.Find(ID);
        }

        public IEnumerable<UserRequest> GetAllRequest()
        {
            var Requests = db.UserRequests.Include(u=>u.user).Include(c=>c.Client).ThenInclude(cu=>cu.User).Include(o=>o.Order).ToList();
            return Requests;
        }

        public IEnumerable<UserRequest> GetRequestToClient(int CLientID)
        {
            var ReqsToClient = db.UserRequests.Where(r => r.ClientId == CLientID).Include(r=>r.Order).Include(u=>u.user).ToList();
            return ReqsToClient;
        }

        public IEnumerable<UserRequest> GetUserRequests(int UserID)
        {
            var UserReqs = db.UserRequests.Where(r => r.UserId == UserID).Include(r => r.Order).Include(u => u.user).ToList();
            return UserReqs;

        }

        public void Update(UserRequest entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.SaveChanges();
        }
    }
}
