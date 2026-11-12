using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
    public interface ILoginRepository<Users>
    {
        Users Find(string UserName,string Password);
        Users FindByPhone(string phone,string password,string portal);
    }
}
