namespace CarStore.Application.Models.Carts.Responses;

public sealed class CartResponse
{
    public required Guid PublicId { get; init; }
    public Guid? UserPublicId { get; init; }
    public CartStatus Status { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
    public IReadOnlyList<CartItemResponse> Items { get; init; } = [];
    public byte[] RowVersion { get; init; } = [];
}
