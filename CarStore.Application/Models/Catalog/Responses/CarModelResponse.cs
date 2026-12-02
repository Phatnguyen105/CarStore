namespace CarStore.Application.Models.Catalog.Responses;

public sealed class CarModelResponse
{
    public required Guid PublicId { get; init; }
    public required Guid CarManufacturerPublicId { get; init; }
    public required string ModelName { get; init; }
    public string? Generation { get; init; }
    public int? ModelYear { get; init; }
    public string? Description { get; init; }
}
