namespace CarStore.Application.Validators.Users;

public sealed class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(request => request.FullName)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(150).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.UserName)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MinimumLength(3).WithMessage(ErrorMessages.MinLength)
            .MaximumLength(256).WithMessage(ErrorMessages.MaxLength)
            .Matches("^[a-zA-Z0-9._-]+$").WithMessage(ErrorMessages.InvalidFormat);

        RuleFor(request => request.Email)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .EmailAddress().WithMessage(ErrorMessages.InvalidEmail)
            .MaximumLength(256).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.Password)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MinimumLength(8).WithMessage(ErrorMessages.MinLength)
            .MaximumLength(128).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.PhoneNumber)
            .MaximumLength(30).WithMessage(ErrorMessages.MaxLength)
            .Matches("^\\+?[0-9][0-9 .()\\-]{6,29}$").WithMessage(ErrorMessages.InvalidPhoneNumber)
            .When(request => !string.IsNullOrWhiteSpace(request.PhoneNumber));
    }
}
