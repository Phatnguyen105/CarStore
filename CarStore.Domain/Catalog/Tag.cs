namespace CarStore.Domain.Catalog;

public class Tag : SoftDeletableEntityBase
{
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
}
