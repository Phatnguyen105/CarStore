namespace CarStore.API.Filters;

public sealed class ValidationActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        AddModelStateErrors(context, errors);

        foreach (var argument in context.ActionArguments.Values.Where(value => value is not null))
        {
            await AddFluentValidationErrorsAsync(
                context.HttpContext,
                argument!,
                errors);
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.Distinct(StringComparer.Ordinal).ToArray(),
                StringComparer.Ordinal));
        }

        await next();
    }

    private static void AddModelStateErrors(
        ActionExecutingContext context,
        IDictionary<string, List<string>> errors)
    {
        foreach (var entry in context.ModelState.Where(entry => entry.Value?.Errors.Count > 0))
        {
            foreach (var error in entry.Value!.Errors)
            {
                var message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? ErrorMessages.BadRequest
                    : error.ErrorMessage;

                AddError(errors, NormalizePropertyName(entry.Key), message);
            }
        }
    }

    private static async Task AddFluentValidationErrorsAsync(
        HttpContext httpContext,
        object argument,
        IDictionary<string, List<string>> errors)
    {
        var modelType = argument.GetType();
        var validatorType = typeof(FluentValidation.IValidator<>).MakeGenericType(modelType);
        var validators = httpContext.RequestServices
            .GetServices(validatorType)
            .Cast<FluentValidation.IValidator>()
            .ToArray();

        if (validators.Length == 0)
        {
            return;
        }

        var validationContextType = typeof(FluentValidation.ValidationContext<>).MakeGenericType(modelType);
        var validationContext = (FluentValidation.IValidationContext)Activator.CreateInstance(
            validationContextType,
            argument)!;

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(
                validationContext,
                httpContext.RequestAborted);

            foreach (var failure in result.Errors.Where(failure => failure is not null))
            {
                AddError(errors, NormalizePropertyName(failure.PropertyName), failure.ErrorMessage);
            }
        }
    }

    private static void AddError(
        IDictionary<string, List<string>> errors,
        string propertyName,
        string message)
    {
        if (!errors.TryGetValue(propertyName, out var messages))
        {
            messages = [];
            errors[propertyName] = messages;
        }

        messages.Add(message);
    }

    private static string NormalizePropertyName(string propertyName)
        => string.IsNullOrWhiteSpace(propertyName) ? "Request" : propertyName;
}
