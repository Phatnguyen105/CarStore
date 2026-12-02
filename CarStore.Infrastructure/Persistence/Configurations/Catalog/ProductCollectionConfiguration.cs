namespace CarStore.Infrastructure.Persistence.Configurations.Catalog;

public sealed class ProductCollectionConfiguration : IEntityTypeConfiguration<ProductCollection>
{
    public void Configure(EntityTypeBuilder<ProductCollection> builder)
    {
        builder.ToTable("ProductCollections");
        builder.HasKey(pc => new { pc.ProductId, pc.CollectionId });

        builder.Property(pc => pc.SortOrder)
            .IsRequired()
            .HasDefaultValue(0);

        builder.HasOne(pc => pc.Collection)
            .WithMany(c => c.ProductCollections)
            .HasForeignKey(pc => pc.CollectionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pc => pc.Product)
            .WithMany(p => p.ProductCollections)
            .HasForeignKey(pc => pc.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(pc => new { pc.CollectionId, pc.SortOrder });
    }
}
