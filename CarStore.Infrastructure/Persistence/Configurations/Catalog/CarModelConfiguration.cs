namespace CarStore.Infrastructure.Persistence.Configurations.Catalog;

public sealed class CarModelConfiguration : SoftDeletableEntityConfiguration<CarModel>
{
    public override void Configure(EntityTypeBuilder<CarModel> builder)
    {
        base.Configure(builder);
        builder.ToTable("CarModels");

        builder.Property(x => x.ModelName)
            .IsRequired()
            .HasMaxLength(180);

        builder.Property(x => x.Generation)
            .HasMaxLength(80)
            .IsRequired(false);

        builder.Property(x => x.ModelYear)
            .IsRequired(false);

        builder.Property(x => x.Description)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.HasIndex(x => new { x.CarManufacturerId, x.ModelName, x.Generation, x.ModelYear });

        builder.ToTable("CarModels", table => table.HasCheckConstraint(
            "CK_CarModels_ModelYear", "[ModelYear] IS NULL OR [ModelYear] BETWEEN 1886 AND 2200"));

        builder.HasOne(x => x.CarManufacturer)
            .WithMany(x => x.CarModels)
            .HasForeignKey(x => x.CarManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
