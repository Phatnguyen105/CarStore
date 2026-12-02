namespace CarStore.Domain.Catalog;

public class ProductTag
{
    private ProductTag() { }
    public ProductTag(long productId, long tagId) { ProductId = productId; TagId = tagId; }

    public long ProductId { get; private set; }
    public long TagId { get; private set; }
    public Product Product { get; private set; } = null!;
    public Tag Tag { get; private set; } = null!;
}
