using System;
using System.Linq;
using AswaqnaBLL.IRepository;
using AswaqnaDAL.Models;
using AswaqnaDAL.Resources;
using AswaqnaDAL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Aswaqnaa.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    public class FetureSubscriptionController : Controller
    {
        private readonly IRepository<FetureSubscription> future;
        private readonly IRepository<Subscriptiontype> subscrip;
        private readonly AswaknaContext db;
        private readonly ILogger<FetureSubscriptionController> logger;
        public FetureSubscriptionController(IRepository<FetureSubscription> future,AswaknaContext db,IRepository<Subscriptiontype> subscrip,ILogger<FetureSubscriptionController> logger)
        {this.future=future;this.db=db;this.subscrip=subscrip;this.logger=logger;}
        public IActionResult Index(){return View(future.List());}
        public IActionResult Details(int id){var plan=future.Find(id);if(plan==null)return NotFound();return View(plan);}
        public IActionResult Create(){Prepare();return View(new FetureSubscriptionViewModel());}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FetureSubscriptionViewModel model)
        {model.Id=0;Prepare();ValidatePlan(model);if(!ModelState.IsValid)return View(model);try{Save(model,null);return RedirectToAction(nameof(Index));}catch(Exception ex){Failure(ex);return View(model);}}
        public IActionResult Edit(int id){var plan=future.Find(id);if(plan==null)return NotFound();if(!plan.IsConfigured)return RedirectToAction(nameof(Details),new{id});Prepare();return View(ToModel(plan));}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id,FetureSubscriptionViewModel model)
        {if(id!=model.Id)return BadRequest();var plan=future.Find(id);if(plan==null)return NotFound();if(!plan.IsConfigured)return BadRequest();Prepare();ValidatePlan(model);if(!ModelState.IsValid)return View(model);try{Save(model,plan);return RedirectToAction(nameof(Details),new{id});}catch(Exception ex){Failure(ex);return View(model);}}
        public IActionResult Delete(int id){var plan=future.Find(id);if(plan==null)return NotFound();return View(plan);}
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed([FromRoute]int id)
        {
            var plan=future.Find(id);if(plan==null)return NotFound();
            try
            {
                using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
                db.Entry(plan).Reload();
                if(plan.IsDefaultFree){ModelState.AddModelError(string.Empty,ValidationMessages.PackageFreeInvalid);return View("Delete",plan);}
                plan.State=false;future.Update(plan);transaction.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex){Failure(ex);return View("Delete",plan);}
        }
        private void Prepare()
        {
            ViewBag.Subscrip=subscrip.List().Select(s=>new {s.Id,Name=s.Id==1?Labels.PackageFreeClassification:s.Id==2?Labels.PackagePaidClassification:s.Id==3?Labels.PackageCommissionClassification:s.Name}).ToList();
        }
        private void ValidatePlan(FetureSubscriptionViewModel model)
        {
            if(model.ProjectLimit<0||model.ProjectLimit>1000||model.MonthlyHomepageCredits<0||model.MonthlyHomepageCredits>1000)ModelState.AddModelError("",Labels.ServiceInvalid);
            if(!subscrip.List().Any(s=>s.Id==model.Id_Subscriptiontype))ModelState.AddModelError(nameof(model.Id_Subscriptiontype),ValidationMessages.PackageClassificationInvalid);
            if(model.IsDefaultFree && (!model.State || model.MonthlyPrice!=0 || model.QuarterlyPrice!=0 || model.AnnualPrice!=0 || model.MonthlyPromotionCredits!=0))ModelState.AddModelError(string.Empty,ValidationMessages.PackageFreeInvalid);
            if(future.List().Any(p=>p.Id!=model.Id && (string.Equals(p.Name,model.Name?.Trim(),StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrEmpty(p.NameEn) && string.Equals(p.NameEn,model.NameEn?.Trim(),StringComparison.OrdinalIgnoreCase)))))ModelState.AddModelError(string.Empty,ValidationMessages.PackageDuplicate);
        }
        private void Save(FetureSubscriptionViewModel model,FetureSubscription plan)
        {
            using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
            if(db.FetureSubscriptions.Any(p=>p.Id!=model.Id && (p.Name==model.Name.Trim() || p.NameEn==model.NameEn.Trim())))throw new System.ComponentModel.DataAnnotations.ValidationException(ValidationMessages.PackageDuplicate);
            if(plan!=null)db.Entry(plan).Reload();
            if(plan!=null && plan.IsDefaultFree && !model.IsDefaultFree && !db.FetureSubscriptions.Any(p=>p.Id!=plan.Id && p.State && p.IsConfigured && p.IsDefaultFree))throw new System.ComponentModel.DataAnnotations.ValidationException(ValidationMessages.PackageFreeRequired);
            if(model.IsDefaultFree){foreach(var old in db.FetureSubscriptions.Where(p=>p.Id!=model.Id && p.IsDefaultFree))old.IsDefaultFree=false;db.SaveChanges();}
            var entity=plan??new FetureSubscription();
            entity.Name=model.Name;
            entity.NameEn=model.NameEn;
            entity.Description=model.Description;
            entity.DescriptionEn=model.DescriptionEn;
            entity.Id_Subscriptiontype=model.Id_Subscriptiontype;
            entity.State=model.State;
            entity.IsDefaultFree=model.IsDefaultFree;
            entity.ActiveListingLimit=model.ActiveListingLimit;
            entity.ListingDurationDays=model.ListingDurationDays;
            entity.MaxImages=model.MaxImages;
            entity.TeamMembersLimit=model.TeamMembersLimit;
            entity.MonthlyPromotionCredits=model.MonthlyPromotionCredits;entity.ProjectLimit=model.ProjectLimit;entity.MonthlyHomepageCredits=model.MonthlyHomepageCredits;
            entity.MonthlyPrice=model.MonthlyPrice;
            entity.QuarterlyPrice=model.QuarterlyPrice;
            entity.AnnualPrice=model.AnnualPrice;
            entity.TaxRate=model.TaxRate;
            entity.Currency=model.Currency;
            entity.Name=entity.Name.Trim();entity.NameEn=entity.NameEn.Trim();entity.Currency=entity.Currency.Trim();
            entity.IsConfigured=true;
            if(plan==null)future.Add(entity);else future.Update(entity);
            transaction.Commit();
        }
        private static FetureSubscriptionViewModel ToModel(FetureSubscription plan)
        {return new FetureSubscriptionViewModel{
            Id=plan.Id,
            IsConfigured=plan.IsConfigured,
            Name=plan.Name,
            NameEn=plan.NameEn,
            Description=plan.Description,
            DescriptionEn=plan.DescriptionEn,
            Id_Subscriptiontype=plan.Id_Subscriptiontype,
            State=plan.State,
            IsDefaultFree=plan.IsDefaultFree,
            ActiveListingLimit=plan.ActiveListingLimit,
            ListingDurationDays=plan.ListingDurationDays,
            MaxImages=plan.MaxImages,
            TeamMembersLimit=plan.TeamMembersLimit,
            MonthlyPromotionCredits=plan.MonthlyPromotionCredits,ProjectLimit=plan.ProjectLimit,MonthlyHomepageCredits=plan.MonthlyHomepageCredits,
            MonthlyPrice=plan.MonthlyPrice,
            QuarterlyPrice=plan.QuarterlyPrice,
            AnnualPrice=plan.AnnualPrice,
            TaxRate=plan.TaxRate,
            Currency=plan.Currency
        };}
        private void Failure(Exception ex)
        {logger.LogError(ex,"Could not save package.");ModelState.AddModelError(string.Empty,ex is System.ComponentModel.DataAnnotations.ValidationException?ex.Message:Messages.SaveFailed);}
    }
}
