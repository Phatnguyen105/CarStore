namespace CarStore.Infrastructure.Persistence.Repositories;

public sealed class UsersRepository : GenericRepository<ApplicationUser>,
    IUsersRepository
{
    public UsersRepository(ApplicationDbContext context) : base(context) { }

    public Task<ApplicationUser?> GetByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().SingleOrDefaultAsync(
            user => user.PublicId == publicId,
            cancellationToken);

    public Task<ApplicationUser?> GetByNormalizedEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().SingleOrDefaultAsync(
            user => user.NormalizedEmail == normalizedEmail,
            cancellationToken);

    public Task<bool> ExistsByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().AnyAsync(user => user.PublicId == publicId, cancellationToken);
}
