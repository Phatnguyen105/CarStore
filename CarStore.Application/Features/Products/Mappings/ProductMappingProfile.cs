namespace CarStore.Application.Features.Products.Mappings;

public sealed class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<ProductVariant, ProductVariantResponse>()
            .ForMember(
                destination => destination.ProductPublicId,
                options => options.MapFrom(source => source.Product.PublicId));

        CreateMap<Product, ProductResponse>()
            .ForMember(
                destination => destination.BrandPublicId,
                options => options.MapFrom(source => source.Brand.PublicId))
            .ForMember(
                destination => destination.CarModelPublicId,
                options => options.MapFrom(source => source.CarModel == null
                    ? (Guid?)null
                    : source.CarModel.PublicId))
            .ForMember(
                destination => destination.CategoryPublicIds,
                options => options.MapFrom(source => source.ProductCategories
                    .Select(link => link.Category.PublicId)))
            .ForMember(
                destination => destination.CollectionPublicIds,
                options => options.MapFrom(source => source.ProductCollections
                    .Select(link => link.Collection.PublicId)))
            .ForMember(
                destination => destination.TagPublicIds,
                options => options.MapFrom(source => source.ProductTags
                    .Select(link => link.Tag.PublicId)));
    }
}
