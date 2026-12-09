using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        public IMemberService _memberService { get; }
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if (memberDetailsToReturn == null)
            {
                TempData["ErrorMessage"] = $"Member with Id {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = $"Member with Id {id} found.";
            return View(memberDetailsToReturn);


        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var isCreated = await _memberService.CreateMemberAsync(model, ct);
            if (!isCreated)
            {
                ModelState.AddModelError("", $"Cannot Create Member.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));

        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member with Id {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var isUpdated = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!isUpdated)
            {
                ModelState.AddModelError("", $"Cannot Update Member with Id {id}.");
                return View(model);
            }
            TempData["SuccessMessage"] = $"Member with Id {id} updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member with Id {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> Delete1Confirmed([FromRoute] int id, CancellationToken ct = default)
        {
           var result = await _memberService.RemoveMemberAsync(id, ct);
            if(!result)
            {
                TempData["ErrorMessage"] = $"Cannot Delete Member with Id {id}.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = $"Member with Id {id} deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
