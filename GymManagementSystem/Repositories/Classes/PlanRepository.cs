using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;

namespace GymManagementSystem.Repositories.Classes;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(GymDbContext dbContext) : base(dbContext) { }

    public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
    {
        return await _set.FindAsync([id], ct);
    }
    public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>> predicate, CancellationToken ct = default) =>
        await _set.AsNoTracking().Where(predicate).ToListAsync(ct);
}
