namespace CarStore.Application.Models.Catalog.Requests;

public sealed class TagRequest
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
}
