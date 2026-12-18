using System.Linq.Expressions;
using EFCoreDemo.Persistence.Entities;

namespace EFCoreDemo.Services.Interfaces;

public interface IDataService<T> where T : BaseEntity
{
    Task<ICollection<T>> GetAll(CancellationToken ct = default);
    Task<T?> Get(int id, CancellationToken ct = default);
    IQueryable<T> Query();
    IQueryable<T> Query(Expression<Func<T, bool>> predicate);
    Task Add(T entity, CancellationToken ct = default);
    Task AddMany(ICollection<T> entities, CancellationToken ct = default);
    Task Update(T entity, CancellationToken ct = default);
    Task UpdateMany(ICollection<T> entities, CancellationToken ct = default);
    Task Delete(T entity, CancellationToken ct = default);
    Task DeleteMany(ICollection<T> entities, CancellationToken ct = default);
}
