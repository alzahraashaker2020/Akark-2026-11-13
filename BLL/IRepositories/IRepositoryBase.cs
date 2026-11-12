using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace APIServices.IRepositories
{
    public interface IRepositoryBase<T>
    {
        void Add(T entity);
        public void AddAsy(T entity);
        void Delete(int id);
        void Update(T entity);
        IQueryable<T> FindAll();
        IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression);
    }
}
