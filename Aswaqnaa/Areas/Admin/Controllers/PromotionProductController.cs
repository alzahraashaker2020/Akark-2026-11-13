using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    public class PromotionProductController : Controller
    {
        private readonly AswaknaContext db;
        private readonly ILogger<PromotionProductController> logger;
        public PromotionProductController(AswaknaContext db,ILogger<PromotionProductController> logger)
        {this.db=db;this.logger=logger;}
        public IActionResult Index(){return View(db.PromotionProducts.AsNoTracking().OrderBy(p=>p.CreditCost).ThenBy(p=>p.Id).ToList());}
        public IActionResult Create(){return View(new PromotionProduct());}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,NameEn,CreditCost,DurationDays,State")] PromotionProduct model)
        {return Save(model,true);}
        public IActionResult Edit(int id)
        {var model=db.PromotionProducts.AsNoTracking().FirstOrDefault(p=>p.Id==id);return model==null?(IActionResult)NotFound():View(model);}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id,[Bind("Id,Name,NameEn,CreditCost,DurationDays,State")] PromotionProduct model)
        {if(id!=model.Id)return BadRequest();return Save(model,false);}
        private IActionResult Save(PromotionProduct model,bool creating)
        {
            model.Name=model.Name?.Trim();model.NameEn=model.NameEn?.Trim();
            if(!ModelState.IsValid)return View(creating?"Create":"Edit",model);
            try
            {
                using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                if(db.PromotionProducts.Any(p=>p.Id!=model.Id && (p.Name==model.Name || p.NameEn==model.NameEn)))throw new ValidationException(ValidationMessages.PromotionProductDuplicate);
                var row=creating?new PromotionProduct():db.PromotionProducts.Find(model.Id);if(row==null)return NotFound();
                row.Name=model.Name;row.NameEn=model.NameEn;row.CreditCost=model.CreditCost;row.DurationDays=model.DurationDays;row.State=model.State;
                if(creating)db.PromotionProducts.Add(row);db.SaveChanges();transaction.Commit();TempData["PackageMessage"]=Messages.SavedSuccessfully;return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {logger.LogError(ex,"Could not save promotion option.");ModelState.AddModelError(string.Empty,ex is ValidationException?ex.Message:Messages.SaveFailed);return View(creating?"Create":"Edit",model);}
        }
    }
}
