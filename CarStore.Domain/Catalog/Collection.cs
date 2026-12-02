namespace CarStore.Domain.Catalog;
public class Collection : SoftDeletableEntityBase
{
    public long? CoverMediaId { get; set; }
    public required string Name { get; set; } = string.Empty;
    public required string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;      
    public bool IsFeatured { get; set; } = false;
    public int SortOrder{ get; set; } = 0;
    public MediaAsset? CoverMedia { get; set; }
    public ICollection<ProductCollection> ProductCollections { get; set; } = new List<ProductCollection>();
}
