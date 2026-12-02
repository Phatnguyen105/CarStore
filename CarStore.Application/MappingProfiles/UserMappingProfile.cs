namespace CarStore.Application.MappingProfiles;

public sealed class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserAddress, UserAddressResponse>();
        CreateMap<ApplicationUser, UserResponse>();
    }
}
