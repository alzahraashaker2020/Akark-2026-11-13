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
    public class AreaController : Controller
    {


            private readonly IRepository<Areaes> area;
            private readonly AswaknaContext db;
            private readonly IRepository<Cites> city;
            public AreaController(IRepository<Areaes> area, AswaknaContext db, IRepository<Cites> city)
            {
                this.area = area;
                this.db = db;
                this.city = city;
            }
            public IActionResult Index()

            {

                var arealist = area.List().Join(db.Cites, G => G.CityId, C => C.Id, (G, C) => new
                {
                    Id = G.Id,
                    Name = G.Name,
                    cityname = C.Name,
                    cityId = G.CityId

                });
                List<AreaViewModel> cityList = new List<AreaViewModel>();
                foreach (var item in arealist)
                {
                    cityList.Add(new AreaViewModel
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Cityname = item.cityname,
                        CityId = item.cityId

                    });
                }

                return View(cityList);
            }

            public IActionResult Details(int id)
            {
                var cit = db.Areaes.Where(Q => Q.Id == id).Join(db.Cites, G => G.CityId, C => C.Id, (G, C) => new
                {
                    Id = G.Id,
                    Name = G.Name,
                    cityname = C.Name,
                    cityId = G.CityId

                }).FirstOrDefault();


                if (cit != null)
                {
                    AreaViewModel areaList = new AreaViewModel
                    {
                        Id = cit.Id,
                        Name = cit.Name,
                        Cityname = cit.cityname,
                        CityId = cit.cityId

                    };
                    return View(areaList);
                }
                else
                {
                    return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
                }
            }
            public IActionResult Delete(int id)
            {
            var cit = db.Areaes.Where(Q => Q.Id == id).Join(db.Cites, G => G.CityId, C => C.Id, (G, C) => new
            {
                Id = G.Id,
                Name = G.Name,
                cityname = C.Name,
                cityId = G.CityId

            }).FirstOrDefault();


            if (cit != null)
            {
                AreaViewModel areaList = new AreaViewModel
                {
                    Id = cit.Id,
                    Name = cit.Name,
                    Cityname = cit.cityname,
                    CityId = cit.cityId

                };
                return View(areaList);
            }
            else
                {
                    return RedirectToAction("Index").WithDanger("خطأ !!", "لا يوجد هذا العنصر");
                }
            }
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Delete(int id, AreaViewModel areaViewModel)
            {
                try
                {
                    area.Delete(id);
                    return RedirectToAction("Index").WithSuccess("احسنت !!", "تم الحذف بنجاح");
                }
                catch (Exception ex)
                {
                    return RedirectToAction("Index").WithWarning("تحذير !!", "لا يمكن الحذف العنصر قد يكون مرتبط ببيانات اخرى");
                }

            }

            public IActionResult Create()
            {
                ViewBag.City = city.List();
                return View();

            }
            [HttpPost]
            public IActionResult Create(AreaViewModel areaViewModel)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        Areaes Gov = new Areaes
                        {
                            Name = areaViewModel.Name,
                            CityId = areaViewModel.CityId

                        };
                        area.Add(Gov);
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
                var cit = area.Find(id);
            ViewBag.City = city.List();
            if (cit != null)
                {
                    AreaViewModel governmentViewModel = new AreaViewModel
                    {
                        Id = cit.Id,
                        Name = cit.Name,
                        CityId = cit.CityId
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
            public IActionResult Edit(AreaViewModel cityViewModel)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        var cit = area.Find(cityViewModel.Id);
                        cit.Name = cityViewModel.Name;
                        cit.CityId = cityViewModel.CityId;

                        area.Update(cit);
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
