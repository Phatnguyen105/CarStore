namespace CarStore.Domain.Catalog;

public class Category : SoftDeletableEntityBase
{
    private readonly List<Category> _children = [];
    private readonly List<ProductCategory> _productCategories = [];
    private Category() { }
    public Category(string name, string slug, long? parentCategoryId = null)
    { Name = name; Slug = slug; ParentCategoryId = parentCategoryId; }

    public long? ParentCategoryId { get; private set; }
    public string Name { get; set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; set; }
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; } = true;
    public Category? ParentCategory { get; private set; }
    public IReadOnlyCollection<Category> Children => _children;
    public IReadOnlyCollection<ProductCategory> ProductCategories => _productCategories;

    public void Update(string name, string slug, string? description, int sortOrder)
    { Name = name; Slug = slug; Description = description; SortOrder = sortOrder; }
    public void MoveTo(long? parentCategoryId) => ParentCategoryId = parentCategoryId;
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
