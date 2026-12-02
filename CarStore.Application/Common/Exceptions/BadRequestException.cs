namespace CarStore.Application.Common.Exceptions;

public class BadRequestException : AppException
{
    public BadRequestException(
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message, ErrorCodes.BadRequest, ErrorTitles.BadRequest, 400, errors) { }
}
