using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IMembershipRepository : IGenericRepository<Membership>
{
    Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(
        Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
    Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
}
