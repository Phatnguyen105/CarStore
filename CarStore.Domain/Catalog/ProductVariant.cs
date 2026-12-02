namespace CarStore.Domain.Catalog;

public class ProductVariant : SoftDeletableEntityBase
{
    public long ProductId { get; set; }
    public required string SKU { get; set; }
    public string? Barcode { get; set; }
    public string? Color { get; set; }
    public required string Scale { get; set; }
    public PackagingType PackagingType { get; set; } = PackagingType.StandardBox;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public CurrencyCode CurrencyCode { get; set; } = CurrencyCode.VND;
    public decimal? ModelLengthMm { get; set; }
    public decimal? ModelWidthMm { get; set; }
    public decimal? ModelHeightMm { get; set; }
    public decimal? ModelWeightG { get; set; }
    public decimal? PackageLengthMm { get; set; }
    public decimal? PackageWidthMm { get; set; }
    public decimal? PackageHeightMm { get; set; }
    public decimal? PackageWeightG { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[] RowVersion { get; private set; } = [];
    public Product Product { get; set; } = null!;
}
