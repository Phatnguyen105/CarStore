namespace CarStore.Domain.Catalog;

public class Brand : SoftDeletableEntityBase
{
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? Description { get; set; }
    public string ? LogoUrl { get; set; }
    public string? Country { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
