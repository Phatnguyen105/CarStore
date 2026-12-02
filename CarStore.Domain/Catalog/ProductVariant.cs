namespace CarStore.Domain.Catalog;

public class ProductVariant : SoftDeletableEntityBase
{
    private ProductVariant() { }
    public ProductVariant(long productId, string sku, string scale, decimal price, CurrencyCode currencyCode)
    { ProductId = productId; SKU = sku; Scale = scale; Price = price; CurrencyCode = currencyCode; }

    public long ProductId { get; private set; }
    public string SKU { get; private set; } = null!;
    public string? Barcode { get; private set; }
    public string? Color { get; set; }
    public string Scale { get; set; } = null!;
    public PackagingType PackagingType { get; private set; } = PackagingType.StandardBox;
    public decimal Price { get; private set; }
    public decimal? CompareAtPrice { get; private set; }
    public decimal? CostPrice { get; private set; }
    public CurrencyCode CurrencyCode { get; private set; } = CurrencyCode.VND;
    public decimal? ModelLengthMm { get; set; }
    public decimal? ModelWidthMm { get; set; }
    public decimal? ModelHeightMm { get; set; }
    public decimal? ModelWeightG { get; set; }
    public decimal? PackageLengthMm { get; set; }
    public decimal? PackageWidthMm { get; set; }
    public decimal? PackageHeightMm { get; set; }
    public decimal? PackageWeightG { get; set; }
    public bool IsActive { get; private set; } = true;
    public byte[] RowVersion { get; private set; } = [];
    public Product Product { get; private set; } = null!;

    public void UpdateIdentity(string sku, string? barcode, string? color, string scale, PackagingType packagingType)
    { SKU = sku; Barcode = barcode; Color = color; Scale = scale; PackagingType = packagingType; }
    public void ChangePrice(decimal price, decimal? compareAtPrice, CurrencyCode currencyCode)
    { Price = price; CompareAtPrice = compareAtPrice; CurrencyCode = currencyCode; }
    public void ChangeCost(decimal? costPrice) => CostPrice = costPrice;
    public void UpdateModelDimensions(decimal? length, decimal? width, decimal? height, decimal? weight)
    { ModelLengthMm = length; ModelWidthMm = width; ModelHeightMm = height; ModelWeightG = weight; }
    public void UpdatePackageDimensions(decimal? length, decimal? width, decimal? height, decimal? weight)
    { PackageLengthMm = length; PackageWidthMm = width; PackageHeightMm = height; PackageWeightG = weight; }
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
