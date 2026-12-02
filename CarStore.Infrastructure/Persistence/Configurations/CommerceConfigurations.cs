namespace CarStore.Infrastructure.Persistence.Configurations;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> b)
    {
        b.ToTable("Users", t => t.HasCheckConstraint("CK_Users_Status", "[Status] IN (0, 1, 2)"));
        b.Property(x => x.Id).ValueGeneratedOnAdd();
        b.Property(x => x.PublicId).HasDefaultValueSql("NEWSEQUENTIALID()").IsRequired();
        b.HasIndex(x => x.PublicId).IsUnique();
        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()").IsRequired();
        b.Property(x => x.UpdatedAt);
        b.Property(x => x.IsDeleted).HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAt);
        b.HasQueryFilter(x => !x.IsDeleted);
        b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        b.Property(x => x.PhoneNumber).HasMaxLength(30);
        b.Property(x => x.Status).HasConversion<byte>().HasColumnType("tinyint").HasDefaultValue(UserStatus.Active);
        b.HasIndex(x => new { x.Status, x.CreatedAt });
    }
}

public sealed class UserAddressConfiguration : SoftDeletableEntityConfiguration<UserAddress>
{
    public override void Configure(EntityTypeBuilder<UserAddress> b)
    {
        base.Configure(b);
        b.ToTable("UserAddresses");
        b.Property(x => x.RecipientName).HasMaxLength(150).IsRequired();
        b.Property(x => x.PhoneNumber).HasMaxLength(30).IsUnicode(false).IsRequired();
        b.Property(x => x.AddressLine1).HasMaxLength(300).IsRequired();
        b.Property(x => x.AddressLine2).HasMaxLength(200);
        b.Property(x => x.Ward).HasMaxLength(120);
        b.Property(x => x.District).HasMaxLength(120);
        b.Property(x => x.Province).HasMaxLength(120).IsRequired();
        b.Property(x => x.CountryCode).HasColumnType("char(2)").HasDefaultValue("VN");
        b.Property(x => x.PostalCode).HasMaxLength(20).IsUnicode(false);
        b.HasIndex(x => x.UserId);
        b.HasIndex(x => x.UserId).IsUnique().HasFilter("[IsDefault] = 1 AND [IsDeleted] = 0");
        b.HasOne(x => x.User).WithMany(x => x.Addresses).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class CartConfiguration : SoftDeletableEntityConfiguration<Cart>
{
    public override void Configure(EntityTypeBuilder<Cart> b)
    {
        base.Configure(b);
        b.ToTable("Carts", t =>
        {
            t.HasCheckConstraint("CK_Carts_OneOwner",
                "([UserId] IS NOT NULL AND [GuestTokenHash] IS NULL) OR ([UserId] IS NULL AND [GuestTokenHash] IS NOT NULL)");
            t.HasCheckConstraint("CK_Carts_Status", "[Status] BETWEEN 0 AND 3");
        });
        b.Property(x => x.GuestTokenHash).HasMaxLength(128).IsUnicode(false);
        b.Property(x => x.Status).HasConversion<byte>().HasColumnType("tinyint").HasDefaultValue(CartStatus.Active);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasIndex(x => new { x.UserId, x.Status });
        b.HasIndex(x => x.GuestTokenHash).IsUnique().HasFilter("[GuestTokenHash] IS NOT NULL");
        b.HasIndex(x => x.UserId).IsUnique().HasFilter("[Status] = 0 AND [UserId] IS NOT NULL AND [IsDeleted] = 0");
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class CartItemConfiguration : BaseEntityConfiguration<CartItem>
{
    public override void Configure(EntityTypeBuilder<CartItem> b)
    {
        base.Configure(b);
        b.ToTable("CartItems", t => t.HasCheckConstraint("CK_CartItems_Quantity", "[Quantity] > 0"));
        b.HasIndex(x => new { x.CartId, x.VariantId }).IsUnique();
        b.HasIndex(x => x.VariantId);
        b.HasOne(x => x.Cart).WithMany(x => x.Items).HasForeignKey(x => x.CartId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Variant).WithMany().HasForeignKey(x => x.VariantId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class OrderConfiguration : BaseEntityConfiguration<Order>
{
    public override void Configure(EntityTypeBuilder<Order> b)
    {
        base.Configure(b);
        b.ToTable("Orders", t =>
        {
            t.HasCheckConstraint("CK_Orders_Subtotal", "[ItemsSubtotalAmount] >= 0");
            t.HasCheckConstraint("CK_Orders_Discounts", "[ItemDiscountAmount] >= 0 AND [OrderDiscountAmount] >= 0");
            t.HasCheckConstraint("CK_Orders_TotalFormula", "[TotalAmount] = [ItemsSubtotalAmount] - [ItemDiscountAmount] - [OrderDiscountAmount] + [ShippingFee] + [TaxAmount]");
            t.HasCheckConstraint("CK_Orders_OrderType", "[OrderType] BETWEEN 0 AND 2");
            t.HasCheckConstraint("CK_Orders_Status", "[Status] BETWEEN 0 AND 7");
            t.HasCheckConstraint("CK_Orders_PaymentStatus", "[PaymentStatus] BETWEEN 0 AND 4");
            t.HasCheckConstraint("CK_Orders_FulfillmentStatus", "[FulfillmentStatus] BETWEEN 0 AND 3");
            t.HasCheckConstraint("CK_Orders_CurrencyCode", "[CurrencyCode] BETWEEN 0 AND 10");
        });
        b.Property(x => x.OrderNumber).HasMaxLength(30).IsUnicode(false).IsRequired();
        b.HasIndex(x => x.OrderNumber).IsUnique();
        b.Property(x => x.CustomerEmail).HasMaxLength(256).IsRequired();
        b.Property(x => x.Status).HasConversion<byte>().HasColumnType("tinyint");
        b.Property(x => x.OrderType).HasConversion<byte>().HasColumnType("tinyint");
        b.Property(x => x.PaymentStatus).HasConversion<byte>().HasColumnType("tinyint");
        b.Property(x => x.FulfillmentStatus).HasConversion<byte>().HasColumnType("tinyint");
        b.Property(x => x.CurrencyCode).HasConversion<byte>().HasColumnType("tinyint");
        foreach (var name in new[] { nameof(Order.ItemsSubtotalAmount), nameof(Order.ItemDiscountAmount), nameof(Order.OrderDiscountAmount), nameof(Order.ShippingFee), nameof(Order.TaxAmount), nameof(Order.TotalAmount) })
            b.Property<decimal>(name).HasPrecision(19, 2);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasIndex(x => new { x.UserId, x.PlacedAt });
        b.HasIndex(x => new { x.Status, x.PlacedAt });
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class OrderItemConfiguration : BaseEntityConfiguration<OrderItem>
{
    public override void Configure(EntityTypeBuilder<OrderItem> b)
    {
        base.Configure(b);
        b.ToTable("OrderItems", t =>
        {
            t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_OrderItems_SubtotalFormula", "[LineSubtotal] = [Quantity] * [UnitPrice]");
            t.HasCheckConstraint("CK_OrderItems_TotalFormula", "[LineTotal] = [LineSubtotal] - [LineDiscountAmount]");
        });
        b.Property(x => x.ProductName).HasMaxLength(300).IsRequired();
        b.Property(x => x.SKU).HasMaxLength(100).IsUnicode(false).IsRequired();
        foreach (var name in new[] { nameof(OrderItem.UnitPrice), nameof(OrderItem.LineSubtotal), nameof(OrderItem.LineDiscountAmount), nameof(OrderItem.LineTotal) })
            b.Property<decimal>(name).HasPrecision(19, 2);
        b.HasIndex(x => x.OrderId);
        b.HasIndex(x => x.VariantId);
        b.HasIndex(x => new { x.Id, x.VariantId }).IsUnique();
        b.HasOne(x => x.Order).WithMany(x => x.Items).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Variant).WithMany().HasForeignKey(x => x.VariantId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class OrderStatusHistoryConfiguration : BaseEntityConfiguration<OrderStatusHistory>
{
    public override void Configure(EntityTypeBuilder<OrderStatusHistory> b)
    {
        base.Configure(b);
        b.ToTable("OrderStatusHistory");
        b.Property(x => x.FromStatus).HasConversion<byte?>().HasColumnType("tinyint");
        b.Property(x => x.ToStatus).HasConversion<byte>().HasColumnType("tinyint").IsRequired();
        b.Property(x => x.Reason).HasMaxLength(500);
        b.HasIndex(x => new { x.OrderId, x.ChangedAt });
        b.HasOne(x => x.Order).WithMany(x => x.StatusHistory).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChangedByUser).WithMany().HasForeignKey(x => x.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
