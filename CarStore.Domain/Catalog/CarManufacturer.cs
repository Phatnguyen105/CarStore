namespace CarStore.Domain.Catalog;

public class CarManufacturer : SoftDeletableEntityBase
{
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? Country { get; set; }    
    public ICollection<CarModel> CarModels { get; set; } = new List<CarModel>();
}
