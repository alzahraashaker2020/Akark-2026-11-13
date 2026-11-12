using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AswaqnaBLL.IRepository
{
    public interface IProductDataRepository
    {
        List<ProductData> FindProductsByServID_ClientID_FieldID(int ProdID,int ClientID,int FieldID);
        List<ProductData> FindProductsByServID_ClientID(int ProdID,int ClientID);
    }
}
