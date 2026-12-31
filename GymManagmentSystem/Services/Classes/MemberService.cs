using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var memberViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMemberShipAsync(memberId, now, ct);
            if (member is null)
                return null;

            var memberShip = member.MemberShipSubscriptions.FirstOrDefault();
            var viewModel = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City} ",
                PlanName = memberShip?.Plan.Name,
                MembershipStartDate = memberShip?.StartDate.ToShortDateString(),
                MembershipEndDate = memberShip?.EndDate.ToShortDateString(),
                MembershipStatus = memberShip is null ? null :
                memberShip?.StartDate <= now ? "Active" : "Upcoming"
            };
            return viewModel;

        }
    }
}
