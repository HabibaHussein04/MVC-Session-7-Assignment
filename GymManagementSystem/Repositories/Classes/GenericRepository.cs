using System.Linq.Expressions;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly GymDbContext _dbContext;
    protected readonly DbSet<TEntity> _set;

    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<TEntity>();
    }

    public Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default)
    {
        IQueryable<TEntity> query = _set.AsNoTracking();
        return predicate is null ? query.CountAsync(ct) : query.CountAsync(predicate, ct);
    }

    public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        await _set.AddAsync(entity, ct);
        return await SaveAsync(ct);
    }

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
    {
        return _set.AsNoTracking().AnyAsync(predicate, ct);
    }

    public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
    {
        _set.Remove(entity);
        return await SaveAsync(ct);
    }

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
    {
        IQueryable<TEntity> query = tracking ? _set : _set.AsNoTracking();
        return query.FirstOrDefaultAsync(predicate, ct);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        return await _set.AsNoTracking().ToListAsync(ct);
    }

    public Task<int> UpdateAsync(CancellationToken ct = default) => SaveAsync(ct);

    private async Task<int> SaveAsync(CancellationToken ct)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // A database constraint can fail even after application-level checks.
            // Clear unsuccessful pending changes and let the service report failure.
            _dbContext.ChangeTracker.Clear();
            return 0;
        }
    }
}
