using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aswaqnaa.Extensions;
using Aswaqnaa.Models;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aswaqnaa.Controllers
{
    [NonController]
    public class MaintainanceController : Controller
    {
        private AswaqnaBLL.IRepository.IRepository<ProductData> productdataRepository;
        private AswaqnaBLL.IRepository.IRepository<Clients> ClientRepository;
        private readonly IWebHostEnvironment hostingEnvironment;
        private AswaqnaBLL.IRepository.IRepository<Maintenance> MaintenanceRepository;


        public MaintainanceController(IRepository<ProductData> _productsdataRepository, IRepository<Clients> _clientsRepository,IRepository<Maintenance> _MaintenanceRepository,
             IWebHostEnvironment _hostingEnvironment)
        {
            productdataRepository = _productsdataRepository;
            ClientRepository = _clientsRepository;
            this.hostingEnvironment = _hostingEnvironment;
            MaintenanceRepository = _MaintenanceRepository;

        }
        [HttpGet]
        public IActionResult Maintainance()
        {

            MaintainanceViewModel maintainanceViewModel = new MaintainanceViewModel
            {
                productDatalst = productdataRepository.List().ToList(),
                clientslst = ClientRepository.List().ToList()
            };

            return View(maintainanceViewModel);
        }

        [HttpPost]
        public IActionResult Maintainance(MaintainanceViewModel model)
        {

            if (ModelState.IsValid)
            {
                string uniqueFileName = null;

                // If the Photos property on the incoming model object is not null and if count > 0,
                // then the user has selected at least one file to upload

                if (model.Images != null && model.Images.Count > 0)
                {
                    // Loop thru each selected file
                    foreach (IFormFile photo in model.Images)
                    {
                        // The file must be uploaded to the images folder in wwwroot
                        // To get the path of the wwwroot folder we are using the injected
                        // IWebHostEnvironment service provided by ASP.NET Core
                        if (string.IsNullOrWhiteSpace(hostingEnvironment.WebRootPath))
                        {
                            hostingEnvironment.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                        }
                        string uploadsFolder =Path.Combine(hostingEnvironment.WebRootPath, "images");
                        // To make sure the file name is unique we are appending a new
                        // GUID value and and an underscore to the file name
                        uniqueFileName = Guid.NewGuid().ToString() + "_" + photo.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        // Use CopyTo() method provided by IFormFile interface to
                        // copy the file to wwwroot/images folder
                        photo.CopyTo(new FileStream(filePath, FileMode.Create));
                    }
                }

                HttpContext.Session.SetObject("LoginedUser", new AppUsers { Id=1});
                AppUsers LoginedUSer = HttpContext.Session.GetObject<AppUsers>("LoginedUser");

                int MaxMaintainId = MaintenanceRepository.MaxId();
                Maintenance newMaintainance = new Maintenance
                {
                    ID= MaxMaintainId,
                    DealerID=model.DealerID,
                    Desc=model.Desc,
                    Date = DateTime.Parse(DateTime.Now.ToString(), CultureInfo.CreateSpecificCulture("ar-EG")),
                    ProductDataID=model.ProductDataID,
                    Image= uniqueFileName
                    ,
                    UserID= LoginedUSer.Id

                };

                MaintenanceRepository.Add(newMaintainance);
                return RedirectToAction("Index","Home");
            }

            return View();
        }
    }
}