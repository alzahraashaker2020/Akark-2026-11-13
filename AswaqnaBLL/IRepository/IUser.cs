using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
   public interface IUser
    {
        IList<AppUsers> GetUsersByRolID(int RolId); 


    }
}
