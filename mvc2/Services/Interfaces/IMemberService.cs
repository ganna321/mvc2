using GymManagement.ViewModels.Members;
using mvc2.ViewModels.Member;

namespace mvc2.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct=default);
        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<UpdateMemberViewModel>GetMemberToUpdatedAsync(int id,CancellationToken ct = default);
        Task<bool>UpdateMemberAsync(int id,UpdateMemberViewModel updateMember, CancellationToken ct = default);
        Task<bool>DeleteMemberAsync(int id, CancellationToken ct = default);
    }

}
