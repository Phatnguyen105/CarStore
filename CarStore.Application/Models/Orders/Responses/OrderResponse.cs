namespace CarStore.Application.Models.Orders.Responses;

public sealed class OrderResponse
{
    public required Guid PublicId { get; init; }
    public required string OrderNumber { get; init; }
    public Guid? UserPublicId { get; init; }
    public required string CustomerEmail { get; init; }
    public OrderType OrderType { get; init; }
    public OrderStatus Status { get; init; }
    public PaymentStatus PaymentStatus { get; init; }
    public FulfillmentStatus FulfillmentStatus { get; init; }
    public CurrencyCode CurrencyCode { get; init; }
    public decimal ItemsSubtotalAmount { get; init; }
    public decimal ItemDiscountAmount { get; init; }
    public decimal OrderDiscountAmount { get; init; }
    public decimal ShippingFee { get; init; }
    public decimal TaxAmount { get; init; }
    public decimal TotalAmount { get; init; }
    public required string RecipientName { get; init; }
    public required string RecipientPhone { get; init; }
    public required string ShippingAddressLine1 { get; init; }
    public string? ShippingAddressLine2 { get; init; }
    public string? ShippingWard { get; init; }
    public string? ShippingDistrict { get; init; }
    public required string ShippingProvince { get; init; }
    public required string ShippingCountryCode { get; init; }
    public string? ShippingPostalCode { get; init; }
    public string? CustomerNote { get; init; }
    public string? AdminNote { get; init; }
    public DateTimeOffset PlacedAt { get; init; }
    public DateTimeOffset? ConfirmedAt { get; init; }
    public DateTimeOffset? CancelledAt { get; init; }
    public DateTimeOffset? CompletedAt { get; init; }
    public IReadOnlyList<OrderItemResponse> Items { get; init; } = [];
    public IReadOnlyList<OrderStatusHistoryResponse> StatusHistory { get; init; } = [];
    public byte[] RowVersion { get; init; } = [];
}
