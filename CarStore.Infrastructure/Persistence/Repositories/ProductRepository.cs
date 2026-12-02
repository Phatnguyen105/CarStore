namespace CarStore.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository : SoftDeleteRepository<Product>,
    IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<PagedResult<Product>> GetPublishedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ValidatePagination(pageNumber, pageSize);

        var query = Entities.AsNoTracking().Where(product => product.Status == ProductStatus.Published);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(product => product.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new(items, totalCount, pageNumber, pageSize);
    }
}
