using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Models;
using GymManagementSystem.Repositoriers;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        // private PlanRepostory planRepository = new PlanRepository();
        //private IPlanRepostory planRepository = new PlanRepository(); // Now we Can switch Implementation

      
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        
        

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);

            return View(planViewModels);
        }
           

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            
            var planToUpdate = await _planService.GetPlanToUpdateAsync(id, ct);

            if (planToUpdate == null)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Edited because it is either not found, inactive, or has active memberships.";
                return RedirectToAction(nameof(Index));
            }
            return View(planToUpdate);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Plan Update Failed due to a concurrency issue. Please try again.");
                return View(updatedPlan);

            }
            else
            {
                
                TempData["SuccessMessage"] = "Plan Updated Successfully.";
                return RedirectToAction(nameof(Index));
            }




     
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {

            var result = await _planService.ToggleActivationStatusAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Activation Status Toggled Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Activation Status Toggle Failed. It may have active memberships or does not exist.";
            }
                return RedirectToAction(nameof(Index));

        }

        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
