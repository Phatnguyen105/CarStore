namespace CarStore.Domain.Customers;

public class UserAddress : SoftDeletableEntityBase
{
    private UserAddress() { }
    public UserAddress(long userId, string recipientName, string phoneNumber, string addressLine1, string province)
    { UserId = userId; RecipientName = recipientName; PhoneNumber = phoneNumber; AddressLine1 = addressLine1; Province = province; }

    public long UserId { get; private set; }
    public string RecipientName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string AddressLine1 { get; set; } = null!;
    public string? AddressLine2 { get; set; }
    public string? Ward { get; set; }
    public string? District { get; set; }
    public string Province { get; set; } = null!;
    public string CountryCode { get; set; } = "VN";
    public string? PostalCode { get; set; }
    public bool IsDefault { get; private set; }
    public ApplicationUser User { get; private set; } = null!;

    public void Update(string recipientName, string phoneNumber, string addressLine1, string? addressLine2,
        string? ward, string? district, string province, string countryCode, string? postalCode)
    { RecipientName = recipientName; PhoneNumber = phoneNumber; AddressLine1 = addressLine1; AddressLine2 = addressLine2; Ward = ward; District = district; Province = province; CountryCode = countryCode; PostalCode = postalCode; }
    public void SetAsDefault() => IsDefault = true;
    public void UnsetDefault() => IsDefault = false;
}
