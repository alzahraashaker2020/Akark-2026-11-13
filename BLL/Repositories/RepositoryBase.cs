using APIServices.IRepositories;
using AswaqnaDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace APIServices.Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected AswaknaContext AswaknaContext { get; set; }
        private DbSet<T> table = null;

        public RepositoryBase(AswaknaContext context)
        {
            this.AswaknaContext = context;
            table = AswaknaContext.Set<T>();
        }
        public void Add(T entity)
        {
            table.Add(entity);
        }

        public void AddAsy(T entity)
        {
            table.AddAsync(entity);
            AswaknaContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var _entity=table.Find (id);
            table.Remove(_entity);
        }

        public IQueryable<T> FindAll()
        {
            return table.AsNoTracking();
        }

        public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression)
        {
            return table.Where(expression).AsNoTracking();
        }

        public void Update(T entity)
        {
            table.Update(entity);
        }

      
    }
}
