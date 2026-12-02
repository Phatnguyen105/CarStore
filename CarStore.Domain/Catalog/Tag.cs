namespace CarStore.Domain.Catalog;

public class Tag : SoftDeletableEntityBase
{
    private readonly List<ProductTag> _productTags = [];
    private Tag() { }
    public Tag(string name, string slug) { Name = name; Slug = slug; }
    public string Name { get; set; } = null!;
    public string Slug { get; private set; } = null!;
    public IReadOnlyCollection<ProductTag> ProductTags => _productTags;
    public void Update(string name, string slug) { Name = name; Slug = slug; }
}
