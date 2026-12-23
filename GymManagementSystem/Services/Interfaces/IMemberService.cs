using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
    Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
    Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
    Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
    Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);
}
