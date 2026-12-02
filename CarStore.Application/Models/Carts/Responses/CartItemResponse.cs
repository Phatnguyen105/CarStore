namespace CarStore.Application.Models.Carts.Responses;

public sealed class CartItemResponse
{
    public required Guid PublicId { get; init; }
    public required Guid VariantPublicId { get; init; }
    public required string SKU { get; init; }
    public string? ProductName { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public CurrencyCode CurrencyCode { get; init; }
}
