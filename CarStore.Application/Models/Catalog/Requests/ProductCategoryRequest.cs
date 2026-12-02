namespace CarStore.Application.Models.Catalog.Requests;

public sealed class ProductCategoryRequest
{
    public required Guid ProductPublicId { get; init; }
    public required Guid CategoryPublicId { get; init; }
    public bool IsPrimary { get; init; }
    public int SortOrder { get; init; }
}
