namespace CarStore.Infrastructure.Persistence.Configurations;

public sealed class ProductVariantConfiguration : SoftDeletableEntityConfiguration<ProductVariant>
{
    public override void Configure(EntityTypeBuilder<ProductVariant> b)
    {
        base.Configure(b);
        b.ToTable("ProductVariants", t =>
        {
            t.HasCheckConstraint("CK_Variants_Price", "[Price] >= 0");
            t.HasCheckConstraint("CK_Variants_CompareAtPrice", "[CompareAtPrice] IS NULL OR [CompareAtPrice] >= [Price]");
            t.HasCheckConstraint("CK_Variants_CostPrice", "[CostPrice] IS NULL OR [CostPrice] >= 0");
            t.HasCheckConstraint("CK_Variants_PackagingType", "[PackagingType] BETWEEN 0 AND 4");
            t.HasCheckConstraint("CK_Variants_CurrencyCode", "[CurrencyCode] BETWEEN 0 AND 10");
        });
        b.Property(x => x.SKU).HasMaxLength(100).IsUnicode(false).IsRequired();
        b.Property(x => x.Barcode).HasMaxLength(100).IsUnicode(false);
        b.Property(x => x.Color).HasMaxLength(100);
        b.Property(x => x.Scale).HasMaxLength(20).IsUnicode(false).IsRequired();
        b.Property(x => x.PackagingType).HasConversion<byte>().HasColumnType("tinyint").HasDefaultValue(PackagingType.StandardBox);
        b.Property(x => x.CurrencyCode).HasConversion<byte>().HasColumnType("tinyint").HasDefaultValue(CurrencyCode.VND);
        b.Property(x => x.Price).HasPrecision(19, 2);
        b.Property(x => x.CompareAtPrice).HasPrecision(19, 2);
        b.Property(x => x.CostPrice).HasPrecision(19, 2);
        foreach (var name in new[] { nameof(ProductVariant.ModelLengthMm), nameof(ProductVariant.ModelWidthMm), nameof(ProductVariant.ModelHeightMm), nameof(ProductVariant.ModelWeightG), nameof(ProductVariant.PackageLengthMm), nameof(ProductVariant.PackageWidthMm), nameof(ProductVariant.PackageHeightMm), nameof(ProductVariant.PackageWeightG) })
            b.Property<decimal?>(name).HasPrecision(10, 2);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasIndex(x => x.SKU).IsUnique();
        b.HasIndex(x => x.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");
        b.HasIndex(x => new { x.ProductId, x.Id }).IsUnique();
        b.HasIndex(x => new { x.Scale, x.Price });
        b.HasOne(x => x.Product).WithMany(x => x.Variants).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class CatalogLinksConfiguration :
    IEntityTypeConfiguration<ProductCategory>, IEntityTypeConfiguration<ProductTag>
{
    public void Configure(EntityTypeBuilder<ProductCategory> b)
    {
        b.ToTable("ProductCategories");
        b.HasKey(x => new { x.ProductId, x.CategoryId });
        b.Property(x => x.IsPrimary).HasDefaultValue(false);
        b.Property(x => x.SortOrder).HasDefaultValue(0);
        b.HasIndex(x => new { x.CategoryId, x.SortOrder });
        b.HasIndex(x => x.ProductId).IsUnique().HasFilter("[IsPrimary] = 1");
        b.HasOne(x => x.Product).WithMany(x => x.ProductCategories).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Category).WithMany(x => x.ProductCategories).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<ProductTag> b)
    {
        b.ToTable("ProductTags");
        b.HasKey(x => new { x.ProductId, x.TagId });
        b.HasIndex(x => new { x.TagId, x.ProductId });
        b.HasOne(x => x.Product).WithMany(x => x.ProductTags).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Tag).WithMany(x => x.ProductTags).HasForeignKey(x => x.TagId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class TagConfiguration : SoftDeletableEntityConfiguration<Tag>
{
    public override void Configure(EntityTypeBuilder<Tag> b)
    {
        base.Configure(b);
        b.ToTable("Tags");
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(120).IsUnicode(false).IsRequired();
        b.HasIndex(x => x.Name).IsUnique();
        b.HasIndex(x => x.Slug).IsUnique();
    }
}

public sealed class ProductMediaConfiguration : BaseEntityConfiguration<ProductMedia>
{
    public override void Configure(EntityTypeBuilder<ProductMedia> b)
    {
        base.Configure(b);
        b.ToTable("ProductMedia");
        b.Property(x => x.DisplayOrder).HasDefaultValue(0);
        b.HasIndex(x => new { x.ProductId, x.DisplayOrder });
        b.HasIndex(x => new { x.VariantId, x.DisplayOrder });
        b.HasIndex(x => new { x.ProductId, x.VariantId, x.MediaAssetId }).IsUnique();
        b.HasIndex(x => x.ProductId).IsUnique().HasFilter("[VariantId] IS NULL AND [IsPrimary] = 1");
        b.HasIndex(x => new { x.ProductId, x.VariantId }).IsUnique().HasFilter("[VariantId] IS NOT NULL AND [IsPrimary] = 1");
        b.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Variant).WithMany().HasForeignKey(x => new { x.ProductId, x.VariantId })
            .HasPrincipalKey(x => new { x.ProductId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.MediaAsset).WithMany().HasForeignKey(x => x.MediaAssetId).OnDelete(DeleteBehavior.Restrict);
    }
}
