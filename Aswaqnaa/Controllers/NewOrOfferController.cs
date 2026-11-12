using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aswaqnaa.Controllers
{
    public class NewOrOfferController : Controller
    {
        private readonly IRepository<Offers> offers;
        private readonly IRepository<ProductData> productData;
        private readonly IRepository<Industries> industries;
        private readonly IProductDataRepository customProductData;

        public NewOrOfferController(IRepository<Offers> Offers, IRepository<ProductData> ProductData,
            IRepository<Industries> Industries, IProductDataRepository CustomProductData)
        {
            offers = Offers;
            productData = ProductData;
            industries = Industries;
            customProductData = CustomProductData;
        }
        public IActionResult New()
        {
            List<ProductData> productDataList = new List<ProductData>();
            foreach(var industry in industries.List())
            {
                var ProdList=productData.List().Where(p => p.ProdOrServ.Category.IndustryId == industry.Id &&  p.ProductField.Field.Name == "السعر").Take(5);
                productDataList.AddRange(ProdList);
            }
            ViewBag.Industries = industries.List();
            ViewBag.IndustryCount = industries.List().Count();
            return View(productDataList);
        }
        public IActionResult Offer()
        {
            var Offers =offers.List();
            List<Offers> OfferList = new List<Offers>();
            List<ProductData> productDataList = new List<ProductData>();
            foreach (var offer in Offers)
            {
                if(offer.NumDays != null)
                {
                    DateTime displaydate = (DateTime)offer.DisplayDate;
                    DateTime todayDate = new DateTime();
                    if (displaydate== todayDate && displaydate.AddDays((double)offer.NumDays) >= todayDate) { }
                    OfferList.Add(offer);
                }
                else
                {
                    DateTime displaydate = (DateTime)offer.DisplayDate;
                    DateTime todayDate = new DateTime();
                    if (displaydate == todayDate) { }
                    OfferList.Add(offer);
                }
            }
            foreach(var off in OfferList)
            {
                var ProductDataLst = customProductData.FindProductsByServID_ClientID((int)off.ProdOrServId, (int)off.ClientId);
                var ProductData = ProductDataLst.Where(p=>p.ProductField.Field.Name=="السعر").FirstOrDefault();
                productDataList.Add(ProductData);
            }
            return View(productDataList);
        }
    }
}
