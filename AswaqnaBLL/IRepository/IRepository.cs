using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
   public interface IRepository<TEntity>
    {
        IEnumerable<TEntity> List();
        TEntity Find(int ID);
        List<TEntity> FindList(int ID);
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(int id);
        void DeleteList(int id);
        int MaxId(); 
    }
}
