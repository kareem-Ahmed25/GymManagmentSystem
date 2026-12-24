using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModel;
using GymManagmentSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;


        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            var plansViewModels = await _planService.GetAllPlansAsync(ct);
            return View(plansViewModels);

        }





        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct) 
        {

            var planViewModel = await _planService.GetPlanToUpdateAsync(id, ct);
            if(planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(planViewModel);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) 
                return View(updatedPlan);
            var result = await _planService.UpdatPlaneAsync(id, updatedPlan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Edited Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Plan failed to be Edited !");
                return View(updatedPlan);
            }
           

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id ,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to change Plan Status";
            return RedirectToAction(nameof(Index));
        }

    }
}

