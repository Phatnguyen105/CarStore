namespace CarStore.Application.Models.Catalog.Requests;

public sealed class CollectionRequest
{
    public Guid? CoverMediaPublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public bool IsFeatured { get; init; }
    public bool IsActive { get; init; } = true;
    public int SortOrder { get; init; }
}
