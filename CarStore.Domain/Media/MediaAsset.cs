namespace CarStore.Domain.Media;

public class MediaAsset : SoftDeletableEntityBase
{
    public MediaType MediaType { get; set; }
    public MediaProvider Provider { get; set; }
    public string? StorageKey { get; set; }
    public string? ProviderAssetId { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? MimeType { get; set; }
    public long? FileSizeBytes { get; set; }
    public int? Height { get; set; }
    public int? Width { get; set; }
    public decimal? DurationSeconds { get; set; }
    public MediaStatus Status { get; set; } = MediaStatus.Uploading;
    public string? AltText { get; set; }
    public ICollection<Collection> Collections { get; set; } = new List<Collection>();
}
