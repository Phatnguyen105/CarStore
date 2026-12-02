namespace CarStore.Application.Models.Catalog.Responses;

public sealed record ProductCollectionResponse(
    Guid ProductPublicId,
    Guid CollectionPublicId,
    int SortOrder);
