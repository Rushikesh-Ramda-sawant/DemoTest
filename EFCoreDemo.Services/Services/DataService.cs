using System.Linq.Expressions;
using EFCoreDemo.Persistence;
using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Services.Services;

public class DataService<T>(AppDbContext dbContext) : IDataService<T> where T : BaseEntity
{
    public async Task<T?> Get(int id, CancellationToken ct = default) =>
        await dbContext.Set<T>().FindAsync([id], ct);

    public async Task<ICollection<T>> GetAll(CancellationToken ct = default) =>
        await dbContext.Set<T>().ToListAsync(ct);

    public IQueryable<T> Query() =>
        dbContext.Set<T>();

    public IQueryable<T> Query(Expression<Func<T, bool>> predicate) =>
        dbContext.Set<T>().Where(predicate);

    public async Task Add(T entity, CancellationToken ct = default)
    {
        await dbContext.Set<T>().AddAsync(entity, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task AddMany(ICollection<T> entities, CancellationToken ct = default)
    {
        await dbContext.AddRangeAsync(entities, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task Update(T entity, CancellationToken ct = default)
    {
        dbContext.Set<T>().Update(entity);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateMany(ICollection<T> entities, CancellationToken ct = default)
    {
        dbContext.UpdateRange(entities);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task Delete(T entity, CancellationToken ct = default)
    {
        dbContext.Set<T>().Remove(entity);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task DeleteMany(ICollection<T> entities, CancellationToken ct = default)
    {
        dbContext.RemoveRange(entities);
        await dbContext.SaveChangesAsync(ct);
    }
}
