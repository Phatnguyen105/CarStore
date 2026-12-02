namespace CarStore.Application.Models.Catalog.Responses;

public sealed class TagResponse
{
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
}
