using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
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


        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Plan updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(updatedPlan);

            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }


        }


    }
}

