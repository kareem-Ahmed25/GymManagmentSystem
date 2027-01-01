using GymManagmentSystem.ViewModels;
using GymManagmentSystem.ViewModels.Members;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMemberService
    {
        //Get All Members [id,name,emial.phone,gender]
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);


        //Create
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        //Edit
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);
    }
}
