using GymManagmentSystem.Repositories.Interfaces;
using AutoMapper;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
          
            var membersViewModel = _mapper.Map<IEnumerable<Member>,IEnumerable<MemberViewModel>> (members);
            return membersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMemberShipAsync(memberId, now, ct);
            if (member is null)
                return null;


            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var memberShip = member.MemberShipSubscriptions.FirstOrDefault();
            if (memberShip is not null)
                viewModel.MembershipStatus = memberShip.StartDate <= now ? "Active" : "Upcoming";
            return viewModel;

        }
    }
}
