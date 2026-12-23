using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IPlanRepository : IGenericRepository<Plan>
{
    Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>> predicate, CancellationToken ct = default);
    Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
}
