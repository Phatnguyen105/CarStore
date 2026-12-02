namespace CarStore.Application.Abstractions.Persistence;

public interface IGenericRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<T?> FindAsync(object[] keyValues, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}
