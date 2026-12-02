namespace CarStore.Domain.Orders;

public class Order : EntityBase
{
    private readonly List<OrderItem> _items = [];
    private readonly List<OrderStatusHistory> _statusHistory = [];
    private Order() { }
    public Order(string orderNumber, string customerEmail, string recipientName, string recipientPhone,
        string shippingAddressLine1, string shippingProvince, CurrencyCode currencyCode, DateTimeOffset placedAt)
    {
        OrderNumber = orderNumber; CustomerEmail = customerEmail; RecipientName = recipientName;
        RecipientPhone = recipientPhone; ShippingAddressLine1 = shippingAddressLine1;
        ShippingProvince = shippingProvince; CurrencyCode = currencyCode; PlacedAt = placedAt;
    }

    public string OrderNumber { get; private set; } = null!;
    public long? UserId { get; private set; }
    public string CustomerEmail { get; private set; } = null!;
    public string? CustomerIdentityHash { get; private set; }
    public OrderType OrderType { get; private set; } = OrderType.Regular;
    public OrderStatus Status { get; private set; } = OrderStatus.PendingPayment;
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Unpaid;
    public FulfillmentStatus FulfillmentStatus { get; private set; } = FulfillmentStatus.Unfulfilled;
    public CurrencyCode CurrencyCode { get; private set; } = CurrencyCode.VND;
    public decimal ItemsSubtotalAmount { get; private set; }
    public decimal ItemDiscountAmount { get; private set; }
    public decimal OrderDiscountAmount { get; private set; }
    public decimal ShippingFee { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string RecipientName { get; private set; } = null!;
    public string RecipientPhone { get; private set; } = null!;
    public string ShippingAddressLine1 { get; private set; } = null!;
    public string? ShippingAddressLine2 { get; private set; }
    public string? ShippingWard { get; private set; }
    public string? ShippingDistrict { get; private set; }
    public string ShippingProvince { get; private set; } = null!;
    public string ShippingCountryCode { get; private set; } = "VN";
    public string? ShippingPostalCode { get; private set; }
    public string? CustomerNote { get; private set; }
    public string? AdminNote { get; private set; }
    public DateTimeOffset PlacedAt { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public ApplicationUser? User { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items;
    public IReadOnlyCollection<OrderStatusHistory> StatusHistory => _statusHistory;

    public void AssignCustomer(long? userId, string? customerIdentityHash)
    { UserId = userId; CustomerIdentityHash = customerIdentityHash; }
    public void SetOrderType(OrderType orderType) => OrderType = orderType;
    public void SetShippingAddress(string recipientName, string recipientPhone, string addressLine1,
        string? addressLine2, string? ward, string? district, string province, string countryCode, string? postalCode)
    { RecipientName = recipientName; RecipientPhone = recipientPhone; ShippingAddressLine1 = addressLine1; ShippingAddressLine2 = addressLine2; ShippingWard = ward; ShippingDistrict = district; ShippingProvince = province; ShippingCountryCode = countryCode; ShippingPostalCode = postalCode; }
    public void SetNotes(string? customerNote, string? adminNote) { CustomerNote = customerNote; AdminNote = adminNote; }
    public void SetAmounts(decimal subtotal, decimal itemDiscount, decimal orderDiscount, decimal shippingFee, decimal tax)
    { ItemsSubtotalAmount = subtotal; ItemDiscountAmount = itemDiscount; OrderDiscountAmount = orderDiscount; ShippingFee = shippingFee; TaxAmount = tax; TotalAmount = subtotal - itemDiscount - orderDiscount + shippingFee + tax; }
    public void AddItem(OrderItem item) => _items.Add(item);
    public void ChangePaymentStatus(PaymentStatus status) => PaymentStatus = status;
    public void ChangeFulfillmentStatus(FulfillmentStatus status) => FulfillmentStatus = status;
    public void ChangeStatus(OrderStatus status, DateTimeOffset changedAt, string? reason = null, long? changedByUserId = null)
    { var previous = Status; Status = status; _statusHistory.Add(new OrderStatusHistory(Id, previous, status, changedAt, reason, changedByUserId)); }
    public void Confirm(DateTimeOffset confirmedAt) { Status = OrderStatus.Confirmed; ConfirmedAt = confirmedAt; }
    public void Cancel(DateTimeOffset cancelledAt) { Status = OrderStatus.Cancelled; CancelledAt = cancelledAt; }
    public void Complete(DateTimeOffset completedAt) { Status = OrderStatus.Completed; CompletedAt = completedAt; }
}
