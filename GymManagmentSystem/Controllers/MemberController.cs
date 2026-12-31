using GymManagmentSystem.Services.Interfaces;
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


    }
}
