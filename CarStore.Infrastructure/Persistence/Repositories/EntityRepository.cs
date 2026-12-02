namespace CarStore.Infrastructure.Persistence.Repositories;

public class EntityRepository<T> : GenericRepository<T>, IEntityRepository<T>
    where T : EntityBase
{
    public EntityRepository(ApplicationDbContext context) : base(context) { }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        await Entities.AsNoTracking().OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    public virtual Task<T?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public virtual Task<T?> GetByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().SingleOrDefaultAsync(
            entity => entity.PublicId == publicId,
            cancellationToken);

    public virtual Task<bool> ExistsByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().AnyAsync(entity => entity.PublicId == publicId, cancellationToken);

    public virtual async Task<PagedResult<T>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ValidatePagination(pageNumber, pageSize);

        var query = Entities.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(entity => entity.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, totalCount, pageNumber, pageSize);
    }

    protected static void ValidatePagination(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be at least 1.");
        if (pageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be between 1 and 100.");
    }
}
