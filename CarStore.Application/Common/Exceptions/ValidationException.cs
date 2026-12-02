namespace CarStore.Application.Common.Exceptions;

public sealed class ValidationException : AppException
{
    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base(ErrorMessages.ValidationFailed, ErrorCodes.Validation, ErrorTitles.Validation, 400, errors) { }

    public ValidationException(string message, IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message, ErrorCodes.Validation, ErrorTitles.Validation, 400, errors) { }
}
