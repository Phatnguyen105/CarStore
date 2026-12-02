namespace CarStore.Domain.Customers;

public class UserAddress : SoftDeletableEntityBase
{
    public long UserId { get; set; }
    public required string RecipientName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? Ward { get; set; }
    public string? District { get; set; }
    public required string Province { get; set; }
    public string CountryCode { get; set; } = "VN";
    public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
