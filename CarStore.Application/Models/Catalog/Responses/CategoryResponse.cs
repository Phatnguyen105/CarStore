namespace CarStore.Application.Models.Catalog.Responses;

public sealed class CategoryResponse
{
    public required Guid PublicId { get; init; }
    public Guid? ParentCategoryPublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
}
