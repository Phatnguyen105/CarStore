namespace CarStore.Application.Common.Exceptions;

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = ErrorMessages.Unauthorized)
        : base(message, ErrorCodes.Unauthorized, ErrorTitles.Unauthorized, 401) { }
}
