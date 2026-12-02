namespace CarStore.Infrastructure.Persistence.Configurations.Catalog;

public sealed class BrandConfiguration : SoftDeletableEntityConfiguration<Brand>
{
    public override void Configure(EntityTypeBuilder<Brand> builder)
    {
        base.Configure(builder);
        
        builder.ToTable("Brands");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(180);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(x => x.LogoUrl)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.Country)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true)
            .IsRequired();
    }
}
