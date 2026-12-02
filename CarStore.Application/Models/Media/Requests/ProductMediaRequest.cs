namespace CarStore.Application.Models.Media.Requests;

public sealed class ProductMediaRequest
{
    public required Guid ProductPublicId { get; init; }
    public Guid? VariantPublicId { get; init; }
    public required Guid MediaAssetPublicId { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsPrimary { get; init; }
}
