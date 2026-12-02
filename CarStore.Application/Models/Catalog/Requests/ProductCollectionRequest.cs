namespace CarStore.Application.Models.Catalog.Requests;

public sealed class ProductCollectionRequest
{
    public required Guid ProductPublicId { get; init; }
    public required Guid CollectionPublicId { get; init; }
    public int SortOrder { get; init; }
}
