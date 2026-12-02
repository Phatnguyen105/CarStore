namespace CarStore.Application.Models.Carts.Requests;

public sealed class UpdateCartItemRequest
{
    public int Quantity { get; init; }
    public byte[] RowVersion { get; init; } = [];
}
