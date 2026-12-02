namespace CarStore.Application.Models.Carts.Requests;

public sealed class CreateCartRequest
{
    public Guid? UserPublicId { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
}
