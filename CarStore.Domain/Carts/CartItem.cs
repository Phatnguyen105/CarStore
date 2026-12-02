namespace CarStore.Domain.Carts;

public class CartItem : EntityBase
{
    private CartItem() { }
    public CartItem(long cartId, long variantId, int quantity)
    { CartId = cartId; VariantId = variantId; Quantity = quantity; }

    public long CartId { get; private set; }
    public long VariantId { get; private set; }
    public int Quantity { get; private set; }
    public Cart Cart { get; private set; } = null!;
    public ProductVariant Variant { get; private set; } = null!;

    public void ChangeQuantity(int quantity) => Quantity = quantity;
    public void IncreaseQuantity(int amount) => Quantity += amount;
    public void DecreaseQuantity(int amount) => Quantity -= amount;
}
