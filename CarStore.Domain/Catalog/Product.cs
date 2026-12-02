namespace CarStore.Domain.Catalog;

public class Product : SoftDeletableEntityBase
{
    private readonly List<ProductVariant> _variants = [];
    private readonly List<ProductCategory> _productCategories = [];
    private readonly List<ProductCollection> _productCollections = [];
    private readonly List<ProductTag> _productTags = [];
    private Product() { }
    public Product(long brandId, string name, string slug)
    { BrandId = brandId; Name = name; Slug = slug; }

    public long BrandId { get; private set; }
    public long? CarModelId { get; private set; }
    public string Name { get; set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public string? Material { get; set; }
    public bool IsLimitedEdition { get; private set; }
    public int? LimitedQuantity { get; private set; }
    public bool IsChaseAvailable { get; private set; }
    public string? ChasePolicy { get; private set; }
    public ProductStatus Status { get; private set; } = ProductStatus.Draft;
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
    public byte[] RowVersion { get; private set; } = [];
    public CarModel? CarModel { get; private set; }
    public Brand Brand { get; private set; } = null!;
    public IReadOnlyCollection<ProductVariant> Variants => _variants;
    public IReadOnlyCollection<ProductCategory> ProductCategories => _productCategories;
    public IReadOnlyCollection<ProductCollection> ProductCollections => _productCollections;
    public IReadOnlyCollection<ProductTag> ProductTags => _productTags;

    public void UpdateDetails(string name, string slug, string? shortDescription, string? description, string? material)
    { Name = name; Slug = slug; ShortDescription = shortDescription; Description = description; Material = material; }
    public void ChangeBrand(long brandId) => BrandId = brandId;
    public void AssignCarModel(long? carModelId) => CarModelId = carModelId;
    public void ConfigureLimitedEdition(bool enabled, int? quantity)
    { IsLimitedEdition = enabled; LimitedQuantity = enabled ? quantity : null; }
    public void ConfigureChase(bool enabled, string? policy)
    { IsChaseAvailable = enabled; ChasePolicy = enabled ? policy : null; }
    public void UpdateSeo(string? title, string? description)
    { SeoTitle = title; SeoDescription = description; }
    public void Publish() => Status = ProductStatus.Published;
    public void Archive() => Status = ProductStatus.Archived;
    public void ReturnToDraft() => Status = ProductStatus.Draft;
}
