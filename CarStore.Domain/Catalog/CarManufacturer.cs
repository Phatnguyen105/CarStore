namespace CarStore.Domain.Catalog;

public class CarManufacturer : SoftDeletableEntityBase
{
    private readonly List<CarModel> _carModels = [];
    private CarManufacturer() { }
    public CarManufacturer(string name, string slug) { Name = name; Slug = slug; }

    public string Name { get; set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Country { get; set; }
    public IReadOnlyCollection<CarModel> CarModels => _carModels;

    public void Update(string name, string slug, string? country)
    { Name = name; Slug = slug; Country = country; }
}
