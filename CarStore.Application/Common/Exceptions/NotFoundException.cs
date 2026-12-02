namespace CarStore.Application.Common.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, ErrorCodes.NotFound, ErrorTitles.NotFound, 404) { }

    public NotFoundException(string resourceName, object identifier)
        : this(ErrorMessages.Format(ErrorMessages.NotFound, resourceName, identifier)) { }
}
