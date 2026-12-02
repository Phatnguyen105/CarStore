namespace CarStore.Domain.Catalog;

public class Product : SoftDeletableEntityBase
{   
    public long BrandId { get; set; }
    public long? CarModelId { get; set; }

    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public string? Material { get; set; }

    public bool IsLimitedEdition  { get; set; }
    public int? LimitedQuantity { get; set; }

    public bool IsChaseAvailable { get; set; }
    public string? ChasePolicy { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
    
    public byte[] RowVersion { get; private set; } = [];
    public CarModel? CarModel { get; set; }
    public Brand Brand { get; set; } = null!;
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
    public ICollection<ProductCollection> ProductCollections { get; set; } = new List<ProductCollection>();
    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
}
