namespace CarStore.Domain.Media;

public class ProductMedia : EntityBase
{
    private ProductMedia() { }
    public ProductMedia(long productId, long mediaAssetId, long? variantId = null, int displayOrder = 0)
    { ProductId = productId; MediaAssetId = mediaAssetId; VariantId = variantId; DisplayOrder = displayOrder; }

    public long ProductId { get; private set; }
    public long? VariantId { get; private set; }
    public long MediaAssetId { get; private set; }
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; private set; }
    public Product Product { get; private set; } = null!;
    public ProductVariant? Variant { get; private set; }
    public MediaAsset MediaAsset { get; private set; } = null!;

    public void ChangeDisplayOrder(int displayOrder) => DisplayOrder = displayOrder;
    public void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;
}
