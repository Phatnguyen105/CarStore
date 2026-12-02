namespace CarStore.Application.MappingProfiles;

public sealed class MediaMappingProfile : Profile
{
    public MediaMappingProfile()
    {
        CreateMap<MediaAsset, MediaAssetResponse>();

        CreateMap<ProductMedia, ProductMediaResponse>()
            .ForMember(
                destination => destination.ProductPublicId,
                options => options.MapFrom(source => source.Product.PublicId))
            .ForMember(
                destination => destination.VariantPublicId,
                options => options.MapFrom(source => source.Variant == null
                    ? (Guid?)null
                    : source.Variant.PublicId))
            .ForMember(
                destination => destination.Media,
                options => options.MapFrom(source => source.MediaAsset));
    }
}
