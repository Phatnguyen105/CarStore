namespace CarStore.Domain.Orders;

public enum OrderStatus : byte
{
    PendingPayment = 0,
    Confirmed = 1,
    Processing = 2,
    PartiallyShipped = 3,
    Shipped = 4,
    Delivered = 5,
    Completed = 6,
    Cancelled = 7
}
