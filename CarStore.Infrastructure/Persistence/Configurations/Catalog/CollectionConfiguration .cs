namespace CarStore.Infrastructure.Persistence.Configurations.Catalog;

public sealed class CollectionConfiguration : SoftDeletableEntityConfiguration<Collection>
{
    public override void Configure(EntityTypeBuilder<Collection> builder)
    {
        base.Configure(builder);
        
        builder.ToTable("Collections");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(180);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);

        builder.HasIndex(x => x.Slug)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasColumnType("nvarchar(max)")
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true)
            .IsRequired();
            
        builder.Property(x => x.IsFeatured)
            .HasDefaultValue(false)
            .IsRequired(); 

        builder.Property(x => x.SortOrder)
            .HasDefaultValue(0)
            .IsRequired();

        builder.HasOne(x => x.CoverMedia)
            .WithMany(x => x.Collections)
            .HasForeignKey(x => x.CoverMediaId)
            .OnDelete(DeleteBehavior.SetNull);
            }
}
