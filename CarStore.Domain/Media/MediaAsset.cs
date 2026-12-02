namespace CarStore.Domain.Media;

public class MediaAsset : SoftDeletableEntityBase
{
    private readonly List<Collection> _collections = [];
    private MediaAsset() { }
    public MediaAsset(MediaType mediaType, MediaProvider provider)
    { MediaType = mediaType; Provider = provider; }

    public MediaType MediaType { get; private set; }
    public MediaProvider Provider { get; private set; }
    public string? StorageKey { get; private set; }
    public string? ProviderAssetId { get; private set; }
    public string? ThumbnailUrl { get; private set; }
    public string? MimeType { get; private set; }
    public long? FileSizeBytes { get; private set; }
    public int? Height { get; private set; }
    public int? Width { get; private set; }
    public decimal? DurationSeconds { get; private set; }
    public MediaStatus Status { get; private set; } = MediaStatus.Uploading;
    public string? AltText { get; set; }
    public IReadOnlyCollection<Collection> Collections => _collections;

    public void SetStorage(string? storageKey, string? providerAssetId) { StorageKey = storageKey; ProviderAssetId = providerAssetId; }
    public void SetMetadata(string? thumbnailUrl, string? mimeType, long? fileSizeBytes, int? width, int? height, decimal? durationSeconds, string? altText)
    { ThumbnailUrl = thumbnailUrl; MimeType = mimeType; FileSizeBytes = fileSizeBytes; Width = width; Height = height; DurationSeconds = durationSeconds; AltText = altText; }
    public void MarkProcessing() => Status = MediaStatus.Processing;
    public void MarkReady() => Status = MediaStatus.Ready;
    public void MarkFailed() => Status = MediaStatus.Failed;
    public void MarkProviderDeleted() => Status = MediaStatus.Deleted;
}
