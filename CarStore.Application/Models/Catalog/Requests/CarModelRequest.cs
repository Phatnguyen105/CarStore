namespace CarStore.Application.Models.Catalog.Requests;

public sealed class CarModelRequest
{
    public required Guid CarManufacturerPublicId { get; init; }
    public required string ModelName { get; init; }
    public string? Generation { get; init; }
    public int? ModelYear { get; init; }
    public string? Description { get; init; }
}
