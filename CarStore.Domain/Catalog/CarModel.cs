namespace CarStore.Domain.Catalog;

public class CarModel : SoftDeletableEntityBase
{
    public long CarManufacturerId { get; set; }

    public required string ModelName { get; set; }
    public string? Generation { get; set; }
    public int? ModelYear { get; set; }
    public string? Description { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();

    public CarManufacturer CarManufacturer { get; set; } = null!;
}
