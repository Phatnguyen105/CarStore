namespace CarStore.Application.Abstractions.Persistence;

public interface IUsersRepository : IGenericRepository<ApplicationUser>
{
    Task<ApplicationUser?> GetByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetByNormalizedEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default);
}
