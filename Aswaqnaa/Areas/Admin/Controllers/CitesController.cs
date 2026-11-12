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
    public class CitesController : Controller
    {

        private readonly IRepository<Governorates> government;
        private readonly AswaknaContext db;
        private readonly IRepository<Cites> city;
        public CitesController(IRepository<Governorates> _Government, AswaknaContext db, IRepository<Cites> city)
        {
            this.government = _Government;
            this.db = db;
            this.city = city;
        }
       
        
        public IActionResult Index()

        {

            var governmentlist = city.List().Join(db.Governorates, G => G.GovernmentId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Governmentname = C.Name,
                GovernmentId = G.GovernmentId

            });
            List<CityViewModel> cityList = new List<CityViewModel>();
            foreach (var item in governmentlist)
            {
                cityList.Add(new CityViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Governmentname = item.Governmentname,
                    GovernmentId = item.GovernmentId

                });
            }

            return View(cityList);
        }

        public IActionResult Details(int id)
        {
            var cit = db.Cites.Where(Q => Q.Id == id).Join(db.Governorates, G => G.GovernmentId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Governmentname = C.Name,
                GovernmentId = G.GovernmentId

            }).FirstOrDefault();


            if (cit != null)
            {
                CityViewModel CitList = new CityViewModel
                {
                    Id = cit.Id,
                    Name = cit.Name,
                    Governmentname = cit.Governmentname,
                    GovernmentId = cit.GovernmentId

                };
                return View(CitList);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
       
        public IActionResult Delete(int id)
        {
            var cit = db.Cites.Where(Q => Q.Id == id).Join(db.Governorates, G => G.GovernmentId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                Governmentname = C.Name,
                GovernmentId = G.GovernmentId

            }).FirstOrDefault();


            if (cit != null)
            {
                CityViewModel CitList = new CityViewModel
                {
                    Id = cit.Id,
                    Name = cit.Name,
                    Governmentname = cit.Governmentname,
                    GovernmentId = cit.GovernmentId

                };
                return View(CitList);
            }
            else
            {
                return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
            }
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, CityViewModel cityViewModel)
        {
            try
            {
                city.Delete(id);
                return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
            }

        }

        public IActionResult Create()
        {
            ViewBag.Government = government.List();
            return View();

        }
        
        [HttpPost]
        public IActionResult Create(CityViewModel cityViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Cites Gov = new Cites
                    {
                        Name = cityViewModel.Name,
                        GovernmentId = cityViewModel.GovernmentId

                    };
                    city.Add(Gov);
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
            var cit = city.Find(id);
            ViewBag.Government = government.List();
            if (cit != null)
            {
                CityViewModel governmentViewModel = new CityViewModel
                {
                    Id = cit.Id,
                    Name = cit.Name,
                    GovernmentId = cit.GovernmentId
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
        public IActionResult Edit(CityViewModel cityViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var cit = city.Find(cityViewModel.Id);
                    cit.Name = cityViewModel.Name;
                    cit.GovernmentId = cityViewModel.GovernmentId;

                    city.Update(cit);
                    return RedirectToAction("Details", new { id = cit.Id }).WithSuccess("احسنت !!", "تم التعديل بنجاح");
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
