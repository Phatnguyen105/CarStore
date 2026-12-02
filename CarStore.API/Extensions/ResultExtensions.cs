namespace CarStore.API.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this Result<T> result,
        HttpContext httpContext)
    {
        if (result.IsSuccess)
        {
            return new OkObjectResult(result.Value);
        }

        var status = result.Error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status400BadRequest
        };

        var title = result.Error.Type switch
        {
            ErrorType.Validation => ErrorTitles.Validation,
            ErrorType.NotFound => ErrorTitles.NotFound,
            ErrorType.Conflict => ErrorTitles.Conflict,
            ErrorType.Unauthorized => ErrorTitles.Unauthorized,
            ErrorType.Forbidden => ErrorTitles.Forbidden,
            _ => ErrorTitles.BadRequest
        };

        var response = ApiErrorResponse.Create(
            httpContext,
            result.Error.Code,
            title,
            status,
            result.Error.Message,
            result.Error.Details);

        return new ObjectResult(response) { StatusCode = status };
    }
}
