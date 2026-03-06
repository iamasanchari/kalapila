using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Pandithan.Project.Kalapila.Data.Context;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Repositories.Implementations;

/// <summary>
/// Generic EF Core repository — provider-agnostic (SQL Server or MySQL).
/// All provider-specific behaviour is controlled by DI registration, not by this class.
/// </summary>
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly KalapilaDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public Repository(KalapilaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(long id) =>
        await _dbSet.FindAsync(id);

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate) =>
        await _dbSet.Where(predicate).ToListAsync();

    public virtual async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate) =>
        await _dbSet.FirstOrDefaultAsync(predicate);

    public virtual async Task AddAsync(TEntity entity) =>
        await _dbSet.AddAsync(entity);

    public virtual void Update(TEntity entity) =>
        _dbSet.Update(entity);

    public virtual void Remove(TEntity entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}
