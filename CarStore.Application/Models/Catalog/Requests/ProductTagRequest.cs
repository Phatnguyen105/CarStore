namespace CarStore.Application.Models.Catalog.Requests;

public sealed class ProductTagRequest
{
    public required Guid ProductPublicId { get; init; }
    public required Guid TagPublicId { get; init; }
}
