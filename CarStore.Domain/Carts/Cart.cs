namespace CarStore.Domain.Carts;

public class Cart : SoftDeletableEntityBase
{
    private readonly List<CartItem> _items = [];
    private Cart() { }
    public Cart(long userId, DateTimeOffset? expiresAt = null)
    { UserId = userId; ExpiresAt = expiresAt; }
    public Cart(string guestTokenHash, DateTimeOffset? expiresAt = null)
    { GuestTokenHash = guestTokenHash; ExpiresAt = expiresAt; }

    public long? UserId { get; private set; }
    public string? GuestTokenHash { get; private set; }
    public CartStatus Status { get; private set; } = CartStatus.Active;
    public DateTimeOffset? ExpiresAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public ApplicationUser? User { get; private set; }
    public IReadOnlyCollection<CartItem> Items => _items;

    public void AddItem(CartItem item) => _items.Add(item);
    public void RemoveItem(CartItem item) => _items.Remove(item);
    public void Convert() => Status = CartStatus.Converted;
    public void Abandon() => Status = CartStatus.Abandoned;
    public void Expire() => Status = CartStatus.Expired;
    public void ChangeExpiration(DateTimeOffset? expiresAt) => ExpiresAt = expiresAt;
}
