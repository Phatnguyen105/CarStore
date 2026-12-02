namespace CarStore.Application.Models.Catalog.Responses;

public sealed class ProductResponse
{
    public required Guid PublicId { get; init; }
    public required Guid BrandPublicId { get; init; }
    public Guid? CarModelPublicId { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public string? ShortDescription { get; init; }
    public string? Description { get; init; }
    public string? Material { get; init; }
    public bool IsLimitedEdition { get; init; }
    public int? LimitedQuantity { get; init; }
    public bool IsChaseAvailable { get; init; }
    public string? ChasePolicy { get; init; }
    public ProductStatus Status { get; init; }
    public string? SeoTitle { get; init; }
    public string? SeoDescription { get; init; }
    public IReadOnlyList<ProductVariantResponse> Variants { get; init; } = [];
    public IReadOnlyList<Guid> CategoryPublicIds { get; init; } = [];
    public IReadOnlyList<Guid> CollectionPublicIds { get; init; } = [];
    public IReadOnlyList<Guid> TagPublicIds { get; init; } = [];
    public byte[] RowVersion { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}
