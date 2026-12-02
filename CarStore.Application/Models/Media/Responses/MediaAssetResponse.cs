namespace CarStore.Application.Models.Media.Responses;

public sealed class MediaAssetResponse
{
    public required Guid PublicId { get; init; }
    public MediaType MediaType { get; init; }
    public MediaProvider Provider { get; init; }
    public string? ThumbnailUrl { get; init; }
    public string? MimeType { get; init; }
    public long? FileSizeBytes { get; init; }
    public int? Width { get; init; }
    public int? Height { get; init; }
    public decimal? DurationSeconds { get; init; }
    public MediaStatus Status { get; init; }
    public string? AltText { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}
