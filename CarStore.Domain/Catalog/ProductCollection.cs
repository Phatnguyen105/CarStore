namespace CarStore.Domain.Catalog;

public class ProductCollection
{
    private ProductCollection() { }
    public ProductCollection(long productId, long collectionId, int sortOrder = 0)
    { ProductId = productId; CollectionId = collectionId; SortOrder = sortOrder; }

    public long ProductId { get; private set; }
    public long CollectionId { get; private set; }
    public int SortOrder { get; set; }
    public Product Product { get; private set; } = null!;
    public Collection Collection { get; private set; } = null!;

    public void ChangeSortOrder(int sortOrder) => SortOrder = sortOrder;
}
