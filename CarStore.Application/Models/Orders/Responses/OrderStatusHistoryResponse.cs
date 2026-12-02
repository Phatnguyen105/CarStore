namespace CarStore.Application.Models.Orders.Responses;

public sealed class OrderStatusHistoryResponse
{
    public OrderStatus? FromStatus { get; init; }
    public OrderStatus ToStatus { get; init; }
    public string? Reason { get; init; }
    public Guid? ChangedByUserPublicId { get; init; }
    public DateTimeOffset ChangedAt { get; init; }
}
