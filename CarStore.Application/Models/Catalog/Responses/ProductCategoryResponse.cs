namespace CarStore.Application.Models.Catalog.Responses;

public sealed record ProductCategoryResponse(
    Guid ProductPublicId,
    Guid CategoryPublicId,
    bool IsPrimary,
    int SortOrder);
