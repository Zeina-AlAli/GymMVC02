using GymManagementSystem.Contexts;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymContext context = new GymContext();
        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
