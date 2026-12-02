namespace CarStore.Application.Models.Catalog.Requests;

public sealed class ProductVariantRequest
{
    public required Guid ProductPublicId { get; init; }
    public required string SKU { get; init; }
    public string? Barcode { get; init; }
    public string? Color { get; init; }
    public required string Scale { get; init; }
    public PackagingType PackagingType { get; init; } = PackagingType.StandardBox;
    public decimal Price { get; init; }
    public decimal? CompareAtPrice { get; init; }
    public decimal? CostPrice { get; init; }
    public CurrencyCode CurrencyCode { get; init; } = CurrencyCode.VND;
    public decimal? ModelLengthMm { get; init; }
    public decimal? ModelWidthMm { get; init; }
    public decimal? ModelHeightMm { get; init; }
    public decimal? ModelWeightG { get; init; }
    public decimal? PackageLengthMm { get; init; }
    public decimal? PackageWidthMm { get; init; }
    public decimal? PackageHeightMm { get; init; }
    public decimal? PackageWeightG { get; init; }
    public bool IsActive { get; init; } = true;
    public byte[]? RowVersion { get; init; }
}
