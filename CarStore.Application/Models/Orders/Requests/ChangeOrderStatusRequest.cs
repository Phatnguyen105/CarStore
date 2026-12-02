namespace CarStore.Application.Models.Orders.Requests;

public sealed class ChangeOrderStatusRequest
{
    public OrderStatus Status { get; init; }
    public string? Reason { get; init; }
    public byte[] RowVersion { get; init; } = [];
}
