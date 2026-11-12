using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AswaqnaDAL.ViewModels
{
    public class IndustriesCategoriesProductsViewModel
    {
        public List<Industries> IndustriesLst { set; get; } = new List<Industries>();

        public List<Categories> categoriesLst { set; get; } = new List<Categories>();
        public List<ProductData> productsDataLst { set; get; } = new List<ProductData>();

    }
}
