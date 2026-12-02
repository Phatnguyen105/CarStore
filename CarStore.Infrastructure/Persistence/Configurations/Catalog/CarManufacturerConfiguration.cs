namespace CarStore.Infrastructure.Persistence.Configurations.Catalog;

public sealed class CarManufacturerConfiguration : SoftDeletableEntityConfiguration<CarManufacturer>
{
    public override void Configure(EntityTypeBuilder<CarManufacturer> builder)
    {
        base.Configure(builder);
        
        builder.ToTable("CarManufacturers");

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

        builder.Property(x => x.Country)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.HasMany(x => x.CarModels)
            .WithOne(x => x.CarManufacturer)
            .HasForeignKey(x => x.CarManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
    
}
