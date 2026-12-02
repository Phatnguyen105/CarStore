namespace CarStore.Domain.Catalog;

public class ProductCategory
{
    private ProductCategory() { }
    public ProductCategory(long productId, long categoryId, bool isPrimary = false, int sortOrder = 0)
    { ProductId = productId; CategoryId = categoryId; IsPrimary = isPrimary; SortOrder = sortOrder; }

    public long ProductId { get; private set; }
    public long CategoryId { get; private set; }
    public bool IsPrimary { get; private set; }
    public int SortOrder { get; set; }
    public Product Product { get; private set; } = null!;
    public Category Category { get; private set; } = null!;

    public void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;
    public void ChangeSortOrder(int sortOrder) => SortOrder = sortOrder;
}
