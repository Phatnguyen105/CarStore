namespace CarStore.Domain.Carts;

public class Cart : SoftDeletableEntityBase
{
    public long? UserId { get; set; }
    public string? GuestTokenHash { get; set; }
    public CartStatus Status { get; set; } = CartStatus.Active;
    public DateTimeOffset? ExpiresAt { get; set; }
    public byte[] RowVersion { get; private set; } = [];
    public ApplicationUser? User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
