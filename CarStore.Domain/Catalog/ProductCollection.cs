namespace CarStore.Domain.Catalog;

public class ProductCollection
{
    public long ProductId { get; set; }
    public long CollectionId { get; set; }
    public int SortOrder { get; set; } = 0;

    public Product Product { get; private set; } = null!;
    public Collection Collection { get; private set; } = null!;
}
