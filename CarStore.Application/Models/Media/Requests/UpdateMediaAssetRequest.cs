namespace CarStore.Application.Models.Media.Requests;

public sealed class UpdateMediaAssetRequest
{
    public string? ThumbnailUrl { get; init; }
    public string? MimeType { get; init; }
    public long? FileSizeBytes { get; init; }
    public int? Width { get; init; }
    public int? Height { get; init; }
    public decimal? DurationSeconds { get; init; }
    public string? AltText { get; init; }
}
