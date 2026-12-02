namespace CarStore.Application.MappingProfiles;

public sealed class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<OrderItem, OrderItemResponse>()
            .ForMember(
                destination => destination.VariantPublicId,
                options => options.MapFrom(source => source.Variant.PublicId));

        CreateMap<OrderStatusHistory, OrderStatusHistoryResponse>()
            .ForMember(
                destination => destination.ChangedByUserPublicId,
                options => options.MapFrom(source => source.ChangedByUser == null
                    ? (Guid?)null
                    : source.ChangedByUser.PublicId));

        CreateMap<Order, OrderResponse>()
            .ForMember(
                destination => destination.UserPublicId,
                options => options.MapFrom(source => source.User == null
                    ? (Guid?)null
                    : source.User.PublicId));
    }
}
