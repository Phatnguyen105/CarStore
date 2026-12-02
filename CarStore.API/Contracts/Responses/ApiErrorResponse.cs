namespace CarStore.API.Contracts.Responses;

public sealed class ApiErrorResponse
{
    public required string Type { get; init; }
    public required string Title { get; init; }
    public required int Status { get; init; }
    public required string Detail { get; init; }
    public required string Instance { get; init; }
    public required string TraceId { get; init; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

    public static ApiErrorResponse Create(
        HttpContext httpContext,
        string type,
        string title,
        int status,
        string detail,
        IReadOnlyDictionary<string, string[]>? errors = null)
        => new()
        {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = httpContext.Request.Path,
            TraceId = httpContext.TraceIdentifier,
            Errors = errors
        };
}
