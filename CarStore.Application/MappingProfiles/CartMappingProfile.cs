namespace CarStore.Application.MappingProfiles;

public sealed class CartMappingProfile : Profile
{
    public CartMappingProfile()
    {
        CreateMap<CartItem, CartItemResponse>()
            .ForMember(
                destination => destination.VariantPublicId,
                options => options.MapFrom(source => source.Variant.PublicId))
            .ForMember(
                destination => destination.SKU,
                options => options.MapFrom(source => source.Variant.SKU))
            .ForMember(
                destination => destination.ProductName,
                options => options.MapFrom(source => source.Variant.Product.Name))
            .ForMember(
                destination => destination.UnitPrice,
                options => options.MapFrom(source => source.Variant.Price))
            .ForMember(
                destination => destination.CurrencyCode,
                options => options.MapFrom(source => source.Variant.CurrencyCode));

        CreateMap<Cart, CartResponse>()
            .ForMember(
                destination => destination.UserPublicId,
                options => options.MapFrom(source => source.User == null
                    ? (Guid?)null
                    : source.User.PublicId));
    }
}
