using GymManagementSystem.Contexts;
using GymManagementSystem.Models;
using GymManagementSystem.Repositoriers;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        // private PlanRepostory planRepository = new PlanRepository();
        //private IPlanRepostory planRepository = new PlanRepository(); // Now we Can switch Implementation

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        
        

        public async Task<IActionResult> Index(CancellationToken ct)
        {
           var plans = await _planRepository.GetPlansAsync(ct);
            return View(plans);
        }
           
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Updated because it is not found or is inactive."; 
                return RedirectToAction(nameof(Index));
            }


            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if(hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Edited because it has active memberships.";

                return RedirectToAction(nameof(Index));
            }
            
            return View(plan);
        }

        
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
