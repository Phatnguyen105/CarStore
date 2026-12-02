namespace CarStore.API.Middlewares;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var error = MapException(exception);

        if (error.Status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Unhandled exception while processing {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Handled {ExceptionType} while processing {Method} {Path}: {Message}",
                exception.GetType().Name,
                httpContext.Request.Method,
                httpContext.Request.Path,
                exception.Message);
        }

        httpContext.Response.StatusCode = error.Status;

        var response = ApiErrorResponse.Create(
            httpContext,
            error.Type,
            error.Title,
            error.Status,
            error.Detail,
            error.Errors);

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }

    private static ExceptionError MapException(Exception exception)
        => exception switch
        {
            AppException appException => new(
                appException.Type,
                appException.Title,
                appException.Status,
                appException.Message,
                appException.Errors),
            DomainException domainException => new(
                ErrorCodes.DomainRule,
                ErrorTitles.DomainRule,
                StatusCodes.Status422UnprocessableEntity,
                domainException.Message),
            DbUpdateConcurrencyException => new(
                ErrorCodes.ConcurrencyConflict,
                ErrorTitles.ConcurrencyConflict,
                StatusCodes.Status409Conflict,
                ErrorMessages.ConcurrencyConflict),
            _ => new(
                ErrorCodes.InternalError,
                ErrorTitles.InternalError,
                StatusCodes.Status500InternalServerError,
                ErrorMessages.InternalError)
        };

    private sealed record ExceptionError(
        string Type,
        string Title,
        int Status,
        string Detail,
        IReadOnlyDictionary<string, string[]>? Errors = null);
}
