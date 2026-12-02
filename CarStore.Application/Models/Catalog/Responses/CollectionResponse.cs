namespace CarStore.Application.Models.Catalog.Responses;

public sealed class CollectionResponse
{
    public required Guid PublicId { get; init; }
    public Guid? CoverMediaPublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public bool IsFeatured { get; init; }
    public bool IsActive { get; init; }
    public int SortOrder { get; init; }
}
