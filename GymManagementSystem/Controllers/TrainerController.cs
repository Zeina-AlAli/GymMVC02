using GymManagementSystem.Services;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
           
            return View(trainers);
        }
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute]int id, CancellationToken ct = default)
        {
            var trainerDetailsToReturn = await _trainerService.GetTrainersDetailsWithSessionAsync(id,ct);
            if (trainerDetailsToReturn == null)
            {
                TempData["ErrorMessage"] = $"Trainer with Id {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = $"Trainer with Id {id} found.";
            return View(trainerDetailsToReturn);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var res = await _trainerService.CreateTrainerAsync(model, ct);
            if(res)
            {
                ModelState.AddModelError("", $"Cannot Create Member.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));

        }
      
    }
}
