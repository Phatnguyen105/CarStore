namespace CarStore.Domain.Orders;

public class OrderItem : EntityBase
{
    private OrderItem() { }
    public OrderItem(long orderId, long variantId, string productName, string sku, int quantity,
        decimal unitPrice, decimal lineDiscountAmount = 0)
    {
        OrderId = orderId; VariantId = variantId; ProductName = productName; SKU = sku;
        Quantity = quantity; UnitPrice = unitPrice; LineSubtotal = quantity * unitPrice;
        LineDiscountAmount = lineDiscountAmount; LineTotal = LineSubtotal - lineDiscountAmount;
    }

    public long OrderId { get; private set; }
    public long VariantId { get; private set; }
    public long? ProductLaunchId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public string SKU { get; private set; } = null!;
    public string? Scale { get; private set; }
    public string? Color { get; private set; }
    public string? PackagingTypeSnapshot { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineSubtotal { get; private set; }
    public decimal LineDiscountAmount { get; private set; }
    public decimal LineTotal { get; private set; }
    public Order Order { get; private set; } = null!;
    public ProductVariant Variant { get; private set; } = null!;

    public void SetProductSnapshot(string? scale, string? color, string? packagingType)
    { Scale = scale; Color = color; PackagingTypeSnapshot = packagingType; }
    public void AssignProductLaunch(long? productLaunchId) => ProductLaunchId = productLaunchId;
}
