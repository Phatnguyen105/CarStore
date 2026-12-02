namespace CarStore.Application.Common.Constants;

public static class ErrorMessages
{
    public const string Required = "{PropertyName} is required";
    public const string InvalidEmail = "Invalid email format";
    public const string InvalidPhoneNumber = "{PropertyName} is not a valid phone number";
    public const string InvalidDate = "{PropertyName} is not a valid date";
    public const string Expired = "{PropertyName} has expired";

    public const string MinLength = "{PropertyName} must be at least {MinLength} characters";
    public const string MaxLength = "{PropertyName} must not exceed {MaxLength} characters";
    public const string ExactLength = "{PropertyName} must be exactly {ExactLength} characters";
    public const string GreaterThan = "{PropertyName} must be greater than {ComparisonValue}";
    public const string GreaterThanOrEqual = "{PropertyName} must be greater than or equal to {ComparisonValue}";
    public const string LessThan = "{PropertyName} must be less than {ComparisonValue}";
    public const string LessThanOrEqual = "{PropertyName} must be less than or equal to {ComparisonValue}";
    public const string Range = "{PropertyName} must be between {From} and {To}";

    public const string OnlyLetters = "{PropertyName} can only contain letters";
    public const string OnlyNumbers = "{PropertyName} can only contain numbers";
    public const string OnlyAlphanumeric = "{PropertyName} can only contain letters and numbers";
    public const string InvalidFormat = "{PropertyName} has an invalid format";
    public const string NotContainSpaces = "{PropertyName} must not contain spaces";
    public const string MustMatch = "{PropertyName} must match {ComparisonProperty}";
    public const string MustNotMatch = "{PropertyName} must not be the same as {ComparisonProperty}";

    public const string ListNotEmpty = "{PropertyName} must not be empty";
    public const string ListMinItems = "{PropertyName} must contain at least {MinItems} items";
    public const string ListMaxItems = "{PropertyName} must contain no more than {MaxItems} items";
    public const string MustBeTrue = "{PropertyName} must be true";
    public const string MustBeFalse = "{PropertyName} must be false";

    public const string AlreadyExists = "{0} with value '{1}' already exists";
    public const string NotExists = "{0} with value '{1}' does not exist";
    public const string NotFound = "{0} with identifier '{1}' was not found";
    public const string AlreadyDeleted = "{0} has already been deleted";
    public const string NotDeletedYet = "{0} is active and cannot be restored";

    public const string CreatedSuccessfully = "Created {0} successfully";
    public const string UpdatedSuccessfully = "Updated {0} successfully";
    public const string DeletedSuccessfully = "Deleted {0} successfully";
    public const string RestoredSuccessfully = "Restored {0} successfully";

    public const string ValidationFailed = "One or more validation errors occurred.";
    public const string BadRequest = "The request is invalid.";
    public const string Unauthorized = "Authentication is required to access this resource.";
    public const string Forbidden = "You do not have permission to access this resource.";
    public const string ConcurrencyConflict = "The resource was changed by another request. Reload it and try again.";
    public const string InternalError = "An unexpected error occurred.";

    public static string Format(string message, params object?[] values)
        => string.Format(message, values);
}
