namespace CarStore.Domain.Orders;

public enum PaymentStatus : byte
{
    Unpaid = 0,
    PartiallyPaid = 1,
    Paid = 2,
    PartiallyRefunded = 3,
    Refunded = 4
}
