namespace CarStore.Infrastructure.Persistence.Repositories;

public sealed class BrandRepository : SoftDeleteRepository<Brand>,
    IBrandRepository
{
    public BrandRepository(ApplicationDbContext context) : base(context) { }
}
