namespace CarStore.Application.Models.Catalog.Requests;

public sealed class CarManufacturerRequest
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Country { get; init; }
}
