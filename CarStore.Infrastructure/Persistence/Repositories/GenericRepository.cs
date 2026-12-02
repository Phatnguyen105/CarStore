namespace CarStore.Infrastructure.Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T>
    where T : class
{
    protected ApplicationDbContext Context { get; }
    protected DbSet<T> Entities { get; }

    public GenericRepository(ApplicationDbContext context)
    {
        Context = context;
        Entities = context.Set<T>();
    }

    public virtual IQueryable<T> Query() => Entities.AsNoTracking();

    public virtual async Task<T?> FindAsync(
        object[] keyValues,
        CancellationToken cancellationToken = default) =>
        await Entities.FindAsync(keyValues, cancellationToken);

    public virtual Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        Entities.AddAsync(entity, cancellationToken).AsTask();

    public virtual Task AddRangeAsync(
        IEnumerable<T> entities,
        CancellationToken cancellationToken = default) =>
        Entities.AddRangeAsync(entities, cancellationToken);

    public virtual void Update(T entity) => Entities.Update(entity);

    public virtual void Remove(T entity) => Entities.Remove(entity);

    public virtual void RemoveRange(IEnumerable<T> entities) => Entities.RemoveRange(entities);
}
