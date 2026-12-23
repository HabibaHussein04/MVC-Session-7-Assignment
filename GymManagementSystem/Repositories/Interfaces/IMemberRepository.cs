using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IMemberRepository : IGenericRepository<Member>
{
    Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
    Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
}
