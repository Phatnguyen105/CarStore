namespace CarStore.Domain.Customers;

public class ApplicationUser : IdentityUser<long>, ISoftDeletable
{
    private readonly List<UserAddress> _addresses = [];
    private ApplicationUser() { }
    public ApplicationUser(string fullName) => FullName = fullName;

    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public string FullName { get; set; } = null!;
    public UserStatus Status { get; private set; } = UserStatus.Active;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public DateTimeOffset? LastLoginAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }
    public IReadOnlyCollection<UserAddress> Addresses => _addresses;

    public void UpdateFullName(string fullName) => FullName = fullName;
    public void RecordLogin(DateTimeOffset loggedInAt) => LastLoginAt = loggedInAt;
    public void Activate() => Status = UserStatus.Active;
    public void Suspend() => Status = UserStatus.Suspended;
    public void Deactivate() => Status = UserStatus.Deactivated;
    public void MarkDeleted(DateTimeOffset deletedAt) { IsDeleted = true; DeletedAt = deletedAt; }
    public void Restore() { IsDeleted = false; DeletedAt = null; }
}
