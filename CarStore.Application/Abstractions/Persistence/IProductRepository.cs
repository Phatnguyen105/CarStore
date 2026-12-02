namespace CarStore.Application.Abstractions.Persistence;

public interface IProductRepository : ISoftDeleteRepository<Product>
{
    Task<PagedResult<Product>> GetPublishedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
