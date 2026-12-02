namespace CarStore.Application.Models.Media.Responses;

public sealed class ProductMediaResponse
{
    public required Guid PublicId { get; init; }
    public required Guid ProductPublicId { get; init; }
    public Guid? VariantPublicId { get; init; }
    public required MediaAssetResponse Media { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsPrimary { get; init; }
}
