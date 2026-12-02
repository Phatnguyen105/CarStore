namespace CarStore.Application.Common.Exceptions;

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = ErrorMessages.Forbidden)
        : base(message, ErrorCodes.Forbidden, ErrorTitles.Forbidden, 403) { }
}
