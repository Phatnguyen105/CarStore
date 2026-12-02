namespace CarStore.Application.Abstractions.Persistence;

public interface IEntityRepository<T> : IGenericRepository<T> where T : EntityBase
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<T?> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default);
    Task<PagedResult<T>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
