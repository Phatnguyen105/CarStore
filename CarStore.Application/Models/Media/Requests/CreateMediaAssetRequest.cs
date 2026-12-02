namespace CarStore.Application.Models.Media.Requests;

public sealed class CreateMediaAssetRequest
{
    public MediaType MediaType { get; init; }
    public MediaProvider Provider { get; init; }
    public string? MimeType { get; init; }
    public string? AltText { get; init; }
}
