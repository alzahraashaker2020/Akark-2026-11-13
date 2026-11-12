using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Aswaqnaa.Areas.Admin.Controllers
{
 [Area("Admin"),Authorize(Roles="Admin")]
 public class SupervisorsController:Controller
 {
  [HttpGet]public IActionResult SupervisorsList()=>RedirectToAction("Index","Administration");
  [HttpGet]public IActionResult Create()=>RedirectToAction("Create","Administration");
  [HttpGet]public IActionResult Edit(int id)=>RedirectToAction("Edit","Administration",new{id});
  [HttpGet]public IActionResult Details(int id)=>RedirectToAction("Edit","Administration",new{id});
 }
}