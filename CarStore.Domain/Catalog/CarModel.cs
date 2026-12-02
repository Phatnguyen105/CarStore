namespace CarStore.Domain.Catalog;

public class CarModel : SoftDeletableEntityBase
{
    private readonly List<Product> _products = [];
    private CarModel() { }
    public CarModel(long carManufacturerId, string modelName)
    { CarManufacturerId = carManufacturerId; ModelName = modelName; }

    public long CarManufacturerId { get; private set; }
    public string ModelName { get; set; } = null!;
    public string? Generation { get; set; }
    public int? ModelYear { get; set; }
    public string? Description { get; set; }
    public IReadOnlyCollection<Product> Products => _products;
    public CarManufacturer CarManufacturer { get; private set; } = null!;

    public void Update(string modelName, string? generation, int? modelYear, string? description)
    { ModelName = modelName; Generation = generation; ModelYear = modelYear; Description = description; }
}
