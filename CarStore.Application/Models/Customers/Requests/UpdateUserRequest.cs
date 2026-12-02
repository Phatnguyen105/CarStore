namespace CarStore.Application.Models.Customers.Requests;

public sealed class UpdateUserRequest
{
    public required string FullName { get; init; }
    public string? PhoneNumber { get; init; }
}
