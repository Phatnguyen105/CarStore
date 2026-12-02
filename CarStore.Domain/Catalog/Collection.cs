namespace CarStore.Domain.Catalog;
public class Collection : SoftDeletableEntityBase
{
    private readonly List<ProductCollection> _productCollections = [];
    private Collection() { }
    public Collection(string name, string slug) { Name = name; Slug = slug; }

    public long? CoverMediaId { get; private set; }
    public string Name { get; set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; private set; } = true;
    public bool IsFeatured { get; private set; }
    public int SortOrder { get; private set; }
    public MediaAsset? CoverMedia { get; private set; }
    public IReadOnlyCollection<ProductCollection> ProductCollections => _productCollections;

    public void Update(string name, string slug, string? description, int sortOrder)
    { Name = name; Slug = slug; Description = description; SortOrder = sortOrder; }
    public void SetCover(long? coverMediaId) => CoverMediaId = coverMediaId;
    public void SetFeatured(bool isFeatured) => IsFeatured = isFeatured;
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
