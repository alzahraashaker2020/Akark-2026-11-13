using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AswaqnaBLL.Repository
{
   public class MaintainanceRepository : IRepository<Maintenance>
    {
        private readonly AswaknaContext db;

        public MaintainanceRepository(AswaknaContext db)
        {
            this.db = db;
        }
        public void Add(Maintenance entity)
        {

            db.Maintenances.Add(entity);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Maintenance maintenance = db.Maintenances.Find(id);
            db.Maintenances.Remove(maintenance);

        }

        public void DeleteList(int id)
        {
            throw new NotImplementedException();
        }

        public Maintenance Find(int ID)
        {
            try
            {
                return db.Maintenances.Find(ID);
            }catch(Exception ex)
            {
                return null;
            }
        }

        public List<Maintenance> FindList(int ID)
        {
            try
            {
                return db.Maintenances.Where(o => o.UserID == ID).Include(o=>o.Users).ToList();

            }catch(Exception ex)
            {
                return null;
            }
        }

        public IEnumerable<Maintenance> List()
        {
            try
            {
                return db.Maintenances.Include(o => o.Users).ToList();

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int MaxId()
        {
            int ID = 1;
            try
            {
                ID = db.Maintenances.Max(o => o.ID);
                ID++;
                return ID;
            }
            catch (Exception ex)
            {
                return ID;
            }
        }

        public void Update(Maintenance entity)
        {
            var maintainance = db.Maintenances.Attach(entity);
            maintainance.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            db.SaveChanges();
        }
    }
}
