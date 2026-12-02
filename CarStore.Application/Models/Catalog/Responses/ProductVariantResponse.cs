namespace CarStore.Application.Models.Catalog.Responses;

public sealed class ProductVariantResponse
{
    public required Guid PublicId { get; init; }
    public required Guid ProductPublicId { get; init; }
    public required string SKU { get; init; }
    public string? Barcode { get; init; }
    public string? Color { get; init; }
    public required string Scale { get; init; }
    public PackagingType PackagingType { get; init; }
    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public CurrencyCode CurrencyCode { get; init; }
    public bool IsActive { get; init; }
    public byte[] RowVersion { get; init; } = [];
}
