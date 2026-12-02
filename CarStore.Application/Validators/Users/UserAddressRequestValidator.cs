namespace CarStore.Application.Validators.Users;

public sealed class UserAddressRequestValidator : AbstractValidator<UserAddressRequest>
{
    public UserAddressRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(request => request.RecipientName)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(150).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.PhoneNumber)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(30).WithMessage(ErrorMessages.MaxLength)
            .Matches("^\\+?[0-9][0-9 .()\\-]{6,29}$").WithMessage(ErrorMessages.InvalidPhoneNumber);

        RuleFor(request => request.AddressLine1)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(300).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.AddressLine2)
            .MaximumLength(200).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.Ward)
            .MaximumLength(120).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.District)
            .MaximumLength(120).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.Province)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .MaximumLength(120).WithMessage(ErrorMessages.MaxLength);

        RuleFor(request => request.CountryCode)
            .NotEmpty().WithMessage(ErrorMessages.Required)
            .Length(2).WithMessage(ErrorMessages.ExactLength)
            .Matches("^[A-Z]{2}$").WithMessage(ErrorMessages.InvalidFormat);

        RuleFor(request => request.PostalCode)
            .MaximumLength(20).WithMessage(ErrorMessages.MaxLength);
    }
}
