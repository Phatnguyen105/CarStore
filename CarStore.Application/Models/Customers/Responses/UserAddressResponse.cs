namespace CarStore.Application.Models.Customers.Responses;

public sealed class UserAddressResponse
{
    public required Guid PublicId { get; init; }
    public required string RecipientName { get; init; }
    public required string PhoneNumber { get; init; }
    public required string AddressLine1 { get; init; }
    public string? AddressLine2 { get; init; }
    public string? Ward { get; init; }
    public string? District { get; init; }
    public required string Province { get; init; }
    public required string CountryCode { get; init; }
    public string? PostalCode { get; init; }
    public bool IsDefault { get; init; }
}
