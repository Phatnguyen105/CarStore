namespace CarStore.Domain.Orders;

public class Order : EntityBase
{
    public required string OrderNumber { get; set; }
    public long? UserId { get; set; }
    public required string CustomerEmail { get; set; }
    public string? CustomerIdentityHash { get; set; }
    public OrderType OrderType { get; set; } = OrderType.Regular;
    public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    public FulfillmentStatus FulfillmentStatus { get; set; } = FulfillmentStatus.Unfulfilled;
    public CurrencyCode CurrencyCode { get; set; } = CurrencyCode.VND;
    public decimal ItemsSubtotalAmount { get; set; }
    public decimal ItemDiscountAmount { get; set; }
    public decimal OrderDiscountAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public required string RecipientName { get; set; }
    public required string RecipientPhone { get; set; }
    public required string ShippingAddressLine1 { get; set; }
    public string? ShippingAddressLine2 { get; set; }
    public string? ShippingWard { get; set; }
    public string? ShippingDistrict { get; set; }
    public required string ShippingProvince { get; set; }
    public string ShippingCountryCode { get; set; } = "VN";
    public string? ShippingPostalCode { get; set; }
    public string? CustomerNote { get; set; }
    public string? AdminNote { get; set; }
    public DateTimeOffset PlacedAt { get; set; }
    public DateTimeOffset? ConfirmedAt { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public byte[] RowVersion { get; private set; } = [];
    public ApplicationUser? User { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
}
