using System.Linq.Expressions;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    public MembershipRepository(GymDbContext dbContext) : base(dbContext) { }

    public Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(
        Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
    {
        IQueryable<Membership> query = _set.AsNoTracking()
            .Include(m => m.Plan).Include(m => m.Member);
        if (predicate is not null)
            query = query.Where(predicate);
        return query.OrderBy(m => m.StartDate).ThenBy(m => m.Id).ToListAsync(ct);
    }
    public Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default) =>
        _set.AsNoTracking().Where(m => m.MemberId == memberId && m.EndDate > now)
            .MaxAsync(m => (DateTime?)m.EndDate, ct);
}
