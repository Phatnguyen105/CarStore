namespace CarStore.Application.Models.Catalog.Requests;

public sealed class BrandRequest
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? Description { get; init; }
    public string? LogoUrl { get; init; }
    public string? Country { get; init; }
    public bool IsActive { get; init; } = true;
}
