namespace CarStore.Application.Common.Models;

public sealed record Error(
    string Code,
    string Message,
    ErrorType Type = ErrorType.Failure,
    IReadOnlyDictionary<string, string[]>? Details = null)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error Validation(
        string message,
        IReadOnlyDictionary<string, string[]>? details = null,
        string code = ErrorCodes.Validation)
        => new(code, message, ErrorType.Validation, details);

    public static Error NotFound(string message, string code = ErrorCodes.NotFound)
        => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string message, string code = ErrorCodes.Conflict)
        => new(code, message, ErrorType.Conflict);

    public static Error Unauthorized(string message = ErrorMessages.Unauthorized)
        => new(ErrorCodes.Unauthorized, message, ErrorType.Unauthorized);

    public static Error Forbidden(string message = ErrorMessages.Forbidden)
        => new(ErrorCodes.Forbidden, message, ErrorType.Forbidden);

    public static Error Failure(string code, string message)
        => new(code, message);
}
