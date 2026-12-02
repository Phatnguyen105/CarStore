namespace CarStore.Domain.Orders;

public class OrderItem : EntityBase
{
    public long OrderId { get; set; }
    public long VariantId { get; set; }
    public long? ProductLaunchId { get; set; }
    public required string ProductName { get; set; }
    public required string SKU { get; set; }
    public string? Scale { get; set; }
    public string? Color { get; set; }
    public string? PackagingTypeSnapshot { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineSubtotal { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal LineTotal { get; set; }
    public Order Order { get; set; } = null!;
    public ProductVariant Variant { get; set; } = null!;
}
