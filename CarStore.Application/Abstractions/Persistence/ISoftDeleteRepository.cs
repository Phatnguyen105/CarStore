namespace CarStore.Application.Abstractions.Persistence;

public interface ISoftDeleteRepository<T> : IEntityRepository<T>
    where T : SoftDeletableEntityBase
{
    Task<T?> GetDeletedByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default);

    void Restore(T entity);
}
