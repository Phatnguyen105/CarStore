namespace CarStore.Application.Common.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, ErrorCodes.Conflict, ErrorTitles.Conflict, 409) { }
}
