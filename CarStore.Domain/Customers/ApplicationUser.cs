using Microsoft.AspNetCore.Identity;

namespace CarStore.Domain.Customers;

public class ApplicationUser : IdentityUser<long>, ISoftDeletable
{
    public Guid PublicId { get; set; } = Guid.NewGuid();
    public required string FullName { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    public ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
}
