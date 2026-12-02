namespace CarStore.Application.Models.Carts.Requests;

public sealed class AddCartItemRequest
{
    public required Guid VariantPublicId { get; init; }
    public int Quantity { get; init; }
}
