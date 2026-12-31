using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
       
        
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct) {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberViewModel);
        }


    }
}
