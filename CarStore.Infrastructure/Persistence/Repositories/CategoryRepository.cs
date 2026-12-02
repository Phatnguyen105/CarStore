namespace CarStore.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository : SoftDeleteRepository<Category>,
    ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }
}
