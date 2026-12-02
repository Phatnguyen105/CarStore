namespace CarStore.Application.Models.Catalog.Requests;

public sealed class CategoryRequest
{
    public Guid? ParentCategoryPublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; } = true;
}
