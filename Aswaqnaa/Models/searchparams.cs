using System;

namespace Aswaqnaa.Models
{
    public class searchParams
    {
        public int? Country_Id { get; set; }
        public int? Gover_Id  { get; set; }
        public int? city_Id { get; set; }
        public int? Area_Id { get; set; }
        public int? Category_Id{ get; set; }
        public int? Product_Id { get; set; }
        public int? Type_Id { get; set; }
        public string Sort {get;set;}
        public string MinPrice { get; set; }
        public string MaxPrice { get; set; }


    }
}
