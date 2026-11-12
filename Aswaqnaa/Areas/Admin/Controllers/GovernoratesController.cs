using Aswaqnaa.Extensions.Alerts;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin,Supervisor")]
    public class GovernoratesController : Controller
    {
        private readonly IRepository<Governorates> government;
        private readonly AswaknaContext db;
        private readonly IRepository<Countres> country;
        public GovernoratesController(IRepository<Governorates> _Government , AswaknaContext db, IRepository<Countres> country)
        {
            this.government = _Government;
            this.db = db;
            this.country = country;
        }
        public IActionResult Index()
        
        {

            var governmentlist = government.List().Join(db.Countres, G => G.CountryID, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Countryname = C.Name,
                CountryId = G.CountryID

            }) ; 
            List<GovernmentViewModel> GovList = new List<GovernmentViewModel>();
            foreach (var item in governmentlist)
            {
                GovList.Add(new GovernmentViewModel
                {
                    Id = item.Id,
                    Name=item.Name,
                    Countryname = item.Countryname,
                    CountryId = item.CountryId

                });
            }

            return View(GovList);
        }

        public IActionResult Details(int id)
        {
            var government = db.Governorates.Where(Q => Q.Id == id).Join(db.Countres, G => G.CountryID, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Countryname = C.Name,
                CountryId = G.CountryID

            }).FirstOrDefault();

            
            if (government != null)
            {
                GovernmentViewModel GovList = new GovernmentViewModel
                {
                    Id = government.Id,
                    Name = government.Name,
                    Countryname = government.Countryname,
                    CountryId = government.CountryId

                };
                return View(GovList);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        public IActionResult Delete(int id)
        {
            var government = db.Governorates.Where(Q => Q.Id == id).Join(db.Countres, G => G.CountryID, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Countryname = C.Name,
                CountryId = G.CountryID

            }).FirstOrDefault();


            if (government != null)
            {
                GovernmentViewModel GovList = new GovernmentViewModel
                {
                    Id = government.Id,
                    Name = government.Name,
                    Countryname = government.Countryname,
                    CountryId = government.CountryId

                };
                return View(GovList);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, GovernmentViewModel governmentViewModel)
        {
            try
            {
                government.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

        public IActionResult Create()
        {
           // ViewBag.Country = country.List();
            return View();

        }
        [HttpPost]
        public IActionResult Create(GovernmentViewModel governmentViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Governorates Gov = new Governorates
                    {
                        Name = governmentViewModel.Name,
                        CountryID = 1 //(Def=> Egypt=(1))governmentViewModel.CountryId

                    };
                    government.Add(Gov);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحفظ بنجاح");
                }
                catch (Exception)
                {
                    return RedirectToAction("Create").WithWarning("تحذير !!", "حدث خطأ اثناء الحفظ");
                }
            }
            else
            {
                return RedirectToAction("Create").WithDanger("خطأ !!", " لم يتم الحفظ");
            }

        }
        public IActionResult Edit(int id)
        {
            var Gover = government.Find(id);
           // ViewBag.Country = country.List();
            if (Gover != null)
            {
                GovernmentViewModel governmentViewModel = new GovernmentViewModel
                {
                    Id = Gover.Id,
                    Name=Gover.Name,
                    CountryId = 1//(egypt=1)Gover.CountryID
                };
                return View(governmentViewModel);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GovernmentViewModel governmentViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Govern = government.Find(governmentViewModel.Id);
                    Govern.Name = governmentViewModel.Name;
                    Govern.CountryID = 1; //governmentViewModel.CountryId(1=egy);

                    government.Update(Govern);
                    return RedirectToAction("Details", new { id = Govern.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
                }
                catch (Exception)
                {
                    return RedirectToAction("Edit").WithWarning("تحذير !!", "حدث خطأ اثناء التعديل");
                }
            }
            else
            {
                return RedirectToAction("Edit").WithDanger("خطأ !!", " لم يتم التعديل");
            }
        }
    }
}
