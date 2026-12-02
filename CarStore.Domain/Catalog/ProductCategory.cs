namespace CarStore.Domain.Catalog;

public class ProductCategory
{
    public long ProductId { get; set; }
    public long CategoryId { get; set; }
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }

    public Product Product { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
