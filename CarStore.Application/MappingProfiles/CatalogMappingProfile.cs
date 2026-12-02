namespace CarStore.Application.MappingProfiles;

public sealed class CatalogMappingProfile : Profile
{
    public CatalogMappingProfile()
    {
        CreateMap<Brand, BrandResponse>();
        CreateMap<CarManufacturer, CarManufacturerResponse>();
        CreateMap<Tag, TagResponse>();

        CreateMap<CarModel, CarModelResponse>()
            .ForMember(
                destination => destination.CarManufacturerPublicId,
                options => options.MapFrom(source => source.CarManufacturer.PublicId));

        CreateMap<Category, CategoryResponse>()
            .ForMember(
                destination => destination.ParentCategoryPublicId,
                options => options.MapFrom(source => source.ParentCategory == null
                    ? (Guid?)null
                    : source.ParentCategory.PublicId));

        CreateMap<Collection, CollectionResponse>()
            .ForMember(
                destination => destination.CoverMediaPublicId,
                options => options.MapFrom(source => source.CoverMedia == null
                    ? (Guid?)null
                    : source.CoverMedia.PublicId));

        CreateMap<ProductCategory, ProductCategoryResponse>()
            .ForCtorParam(
                "productPublicId",
                options => options.MapFrom(source => source.Product.PublicId))
            .ForCtorParam(
                "categoryPublicId",
                options => options.MapFrom(source => source.Category.PublicId));

        CreateMap<ProductCollection, ProductCollectionResponse>()
            .ForCtorParam(
                "productPublicId",
                options => options.MapFrom(source => source.Product.PublicId))
            .ForCtorParam(
                "collectionPublicId",
                options => options.MapFrom(source => source.Collection.PublicId));

        CreateMap<ProductTag, ProductTagResponse>()
            .ForCtorParam(
                "productPublicId",
                options => options.MapFrom(source => source.Product.PublicId))
            .ForCtorParam(
                "tagPublicId",
                options => options.MapFrom(source => source.Tag.PublicId));
    }
}
