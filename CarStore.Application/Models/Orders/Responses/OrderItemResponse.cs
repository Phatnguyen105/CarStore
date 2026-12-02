namespace CarStore.Application.Models.Orders.Responses;

public sealed class OrderItemResponse
{
    public required Guid PublicId { get; init; }
    public required Guid VariantPublicId { get; init; }
    public required string ProductName { get; init; }
    public required string SKU { get; init; }
    public string? Scale { get; init; }
    public string? Color { get; init; }
    public string? PackagingTypeSnapshot { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal LineSubtotal { get; init; }
    public decimal LineDiscountAmount { get; init; }
    public decimal LineTotal { get; init; }
}
