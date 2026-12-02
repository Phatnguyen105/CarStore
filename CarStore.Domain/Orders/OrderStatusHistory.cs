namespace CarStore.Domain.Orders;

public class OrderStatusHistory : EntityBase
{
    private OrderStatusHistory() { }
    public OrderStatusHistory(long orderId, OrderStatus? fromStatus, OrderStatus toStatus,
        DateTimeOffset changedAt, string? reason = null, long? changedByUserId = null)
    { OrderId = orderId; FromStatus = fromStatus; ToStatus = toStatus; ChangedAt = changedAt; Reason = reason; ChangedByUserId = changedByUserId; }

    public long OrderId { get; private set; }
    public OrderStatus? FromStatus { get; private set; }
    public OrderStatus ToStatus { get; private set; }
    public string? Reason { get; private set; }
    public long? ChangedByUserId { get; private set; }
    public DateTimeOffset ChangedAt { get; private set; }
    public Order Order { get; private set; } = null!;
    public ApplicationUser? ChangedByUser { get; private set; }
}
