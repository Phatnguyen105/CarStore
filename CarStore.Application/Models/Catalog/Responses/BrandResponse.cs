namespace CarStore.Application.Models.Catalog.Responses;

public sealed class BrandResponse
{
    public required Guid PublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public string? LogoUrl { get; init; }
    public string? Country { get; init; }
    public bool IsActive { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}
