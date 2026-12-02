namespace CarStore.Domain.Catalog;

public class ProductTag
{
    public long ProductId { get; set; }
    public long TagId { get; set; }

    public Product Product { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
