namespace CarStore.Domain.Orders;

public class OrderStatusHistory : EntityBase
{
    public long OrderId { get; set; }
    public OrderStatus? FromStatus { get; set; }
    public OrderStatus ToStatus { get; set; }
    public string? Reason { get; set; }
    public long? ChangedByUserId { get; set; }
    public DateTimeOffset ChangedAt { get; set; }

    public Order Order { get; set; } = null!;
    public ApplicationUser? ChangedByUser { get; set; }
}
