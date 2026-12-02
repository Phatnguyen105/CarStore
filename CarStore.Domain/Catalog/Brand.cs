namespace CarStore.Domain.Catalog;

public class Brand : SoftDeletableEntityBase
{
    private readonly List<Product> _products = [];
    private Brand() { }
    public Brand(string name, string slug) { Name = name; Slug = slug; }

    public string Name { get; set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? Country { get; set; }
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<Product> Products => _products;

    public void Update(string name, string slug, string? description, string? logoUrl, string? country)
    { Name = name; Slug = slug; Description = description; LogoUrl = logoUrl; Country = country; }
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
