using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
    public interface IRequestDetailsRepository
    {
        List<RequestDetails> FindListByClientId(int ID);
    }
}
