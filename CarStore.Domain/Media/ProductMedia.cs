namespace CarStore.Domain.Media;

public class ProductMedia : EntityBase
{
    public long ProductId { get; set; }
    public long? VariantId { get; set; }
    public long MediaAssetId { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
    public Product Product { get; set; } = null!;
    public ProductVariant? Variant { get; set; }
    public MediaAsset MediaAsset { get; set; } = null!;
}
