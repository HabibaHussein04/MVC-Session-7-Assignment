using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MemberRepository : GenericRepository<Member>, IMemberRepository
{
    public MemberRepository(GymDbContext dbContext) : base(dbContext) { }

    public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
    {
        // Prefer the current membership, otherwise the closest upcoming one.
        // Select its ID first, then load the member with a filtered Include.
        // This keeps the same behavior without needing a provider-specific APPLY.
        var membershipId = await _dbContext.Memberships.AsNoTracking()
            .Where(x => x.MemberId == memberId && x.EndDate > now)
            .OrderBy(x => x.StartDate)
            .ThenBy(x => x.Id)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync(ct);

        return await _dbContext.Members.AsNoTracking()
            .Include(m => m.Memberships.Where(x => x.Id == membershipId))
            .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(m => m.Id == memberId, ct);
    }
    public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default) =>
        _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
}
