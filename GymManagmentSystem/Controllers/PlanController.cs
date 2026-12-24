using GymManagmentSystem.Contexts;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return View(plans);
        }

         



        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct) 
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive )
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate >DateTime.Now , ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);

        }

    }
}

