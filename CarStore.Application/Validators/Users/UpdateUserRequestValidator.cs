namespace CarStore.Application.Validators.Users;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(request => request.FullName)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(150).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.PhoneNumber)
            .MaximumLength(30).WithMessage(ErrorMessages.MaxLength)
            .Matches("^\\+?[0-9][0-9 .()\\-]{6,29}$").WithMessage(ErrorMessages.InvalidPhoneNumber)
            .When(request => !string.IsNullOrWhiteSpace(request.PhoneNumber));
    }
}
