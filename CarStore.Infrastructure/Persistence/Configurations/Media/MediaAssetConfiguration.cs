namespace CarStore.Infrastructure.Persistence.Configurations.Media;

public class MediaAssetConfiguration : SoftDeletableEntityConfiguration<MediaAsset>
{
    public override void Configure(EntityTypeBuilder<MediaAsset> builder)
    {
        base.Configure(builder);
        builder.ToTable("MediaAssets", table =>
        {
            table.HasCheckConstraint("CK_MediaAssets_MediaType", "[MediaType] BETWEEN 0 AND 2");
            table.HasCheckConstraint("CK_MediaAssets_Provider", "[Provider] BETWEEN 0 AND 2");
            table.HasCheckConstraint("CK_MediaAssets_Status", "[Status] BETWEEN 0 AND 4");
        });

        builder.Property(x => x.MediaType)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.Provider)
            .HasConversion<byte>()
            .HasColumnType("tinyint")
            .IsRequired();

        builder.Property(x => x.StorageKey)
            .HasMaxLength(500);

        builder.Property(x => x.ProviderAssetId)
            .HasMaxLength(200);

        builder.Property(x => x.ThumbnailUrl)
            .HasMaxLength(1000);

        builder.Property(x => x.MimeType)
            .HasMaxLength(100);

        builder.Property(x => x.AltText)
            .HasMaxLength(300);

        builder.Property(x => x.Status).HasConversion<byte>().HasColumnType("tinyint");
        builder.Property(x => x.DurationSeconds).HasPrecision(10, 2);
        builder.HasIndex(x => new { x.Provider, x.ProviderAssetId }).IsUnique()
            .HasFilter("[ProviderAssetId] IS NOT NULL");
        builder.HasIndex(x => new { x.MediaType, x.Status });

    }
}
