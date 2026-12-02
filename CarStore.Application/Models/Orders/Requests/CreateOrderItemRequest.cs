namespace CarStore.Application.Models.Orders.Requests;

public sealed class CreateOrderItemRequest
{
    public required Guid VariantPublicId { get; init; }
    public Guid? ProductLaunchPublicId { get; init; }
    public int Quantity { get; init; }
}
