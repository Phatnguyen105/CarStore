namespace CarStore.Infrastructure.Persistence.Configurations.Catalog;

public sealed class ProductConfiguration : SoftDeletableEntityConfiguration<Product>
{
    public override void Configure(EntityTypeBuilder<Product> builder)
    {
        base.Configure(builder);

        builder.ToTable("Products", table =>
        {
            table.HasCheckConstraint(
                "CK_Products_LimitedQuantity",
                "[LimitedQuantity] IS NULL OR [LimitedQuantity] > 0");

            table.HasCheckConstraint(
                "CK_Products_Status",
                "[Status] IN (0, 1, 2)");
        });

        builder.Property(x => x.Name)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasMaxLength(350)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ShortDescription)
            .HasMaxLength(1000);

        builder.Property(x => x.Material)
            .HasMaxLength(150);

        builder.Property(x => x.IsLimitedEdition)
            .HasDefaultValue(false);

        builder.Property(x => x.LimitedQuantity)
            .IsRequired(false);

        builder.Property(x => x.IsChaseAvailable)
            .HasDefaultValue(false);

        builder.Property(x => x.ChasePolicy)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .HasDefaultValue(ProductStatus.Draft)
            .IsRequired();

        builder.Property(x => x.SeoTitle)
            .HasMaxLength(180);

        builder.Property(x => x.SeoDescription)
            .HasMaxLength(320);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.HasIndex(x => new
        {
            x.BrandId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.CarModelId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.Status,
            x.CreatedAt
        });

        builder.HasOne(x => x.Brand)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CarModel)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CarModelId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
