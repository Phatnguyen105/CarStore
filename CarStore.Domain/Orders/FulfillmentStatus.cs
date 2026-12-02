namespace CarStore.Domain.Orders;

public enum FulfillmentStatus : byte
{
    Unfulfilled = 0,
    PartiallyFulfilled = 1,
    Fulfilled = 2,
    Returned = 3
}
