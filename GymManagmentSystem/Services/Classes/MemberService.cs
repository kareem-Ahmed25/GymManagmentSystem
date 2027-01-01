using GymManagmentSystem.Repositories.Interfaces;
using AutoMapper;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Members;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels;

namespace GymManagmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper mapper,IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(member, ct);
            return result > 0;
        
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

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
            if (member is null)
                return false;
           var now = DateTime.Now;
            if(await _membershipRepository.AnyAsync(ms => ms.MemberId == memberId && ms.EndDate > now, ct))
                return false;


            var result = await _memberRepository.DeleteAsync(member, ct);
            return result > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if(member is null)
                return false;
            if(await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;
            if(await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;
            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            return await _memberRepository.UpdateAsync(ct)>0;
        }
    }
}
