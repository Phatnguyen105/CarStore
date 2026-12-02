namespace CarStore.Application.Models.Customers.Responses;

public sealed class UserResponse
{
    public required Guid PublicId { get; init; }
    public required string FullName { get; init; }
    public string? UserName { get; init; }
    public string? Email { get; init; }
    public bool EmailConfirmed { get; init; }
    public string? PhoneNumber { get; init; }
    public bool PhoneNumberConfirmed { get; init; }
    public UserStatus Status { get; init; }
    public DateTimeOffset? LastLoginAt { get; init; }
    public IReadOnlyList<UserAddressResponse> Addresses { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; }
}
