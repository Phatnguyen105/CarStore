namespace CarStore.Application.Models.Orders.Requests;

public sealed class CreateOrderRequest
{
    public Guid? UserPublicId { get; init; }
    public required string CustomerEmail { get; init; }
    public OrderType OrderType { get; init; } = OrderType.Regular;
    public CurrencyCode CurrencyCode { get; init; } = CurrencyCode.VND;
    public required string RecipientName { get; init; }
    public required string RecipientPhone { get; init; }
    public required string ShippingAddressLine1 { get; init; }
    public string? ShippingAddressLine2 { get; init; }
    public string? ShippingWard { get; init; }
    public string? ShippingDistrict { get; init; }
    public required string ShippingProvince { get; init; }
    public string ShippingCountryCode { get; init; } = "VN";
    public string? ShippingPostalCode { get; init; }
    public string? CustomerNote { get; init; }
    public IReadOnlyList<CreateOrderItemRequest> Items { get; init; } = [];
}
