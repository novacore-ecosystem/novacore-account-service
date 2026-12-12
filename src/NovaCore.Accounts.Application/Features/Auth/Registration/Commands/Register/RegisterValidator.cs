using NovaCore.Accounts.Application.Common.Validation;

namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.Register;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(100)
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(200);

        RuleFor(x => x.DisplayName)
            .MaximumLength(200);

        RuleFor(x => x.FirstName)
            .MaximumLength(100);

        RuleFor(x => x.MiddleName)
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .MaximumLength(100);

        RuleFor(x => x)
            .Must(HasBothNamesOrNone)
            .WithMessage("First name and last name must be given together.");

        RuleFor(x => x.PhoneNumber)
            .IsPhoneNumber();
    }

    private static bool HasBothNamesOrNone(RegisterCommand command)
        => string.IsNullOrWhiteSpace(command.FirstName) == string.IsNullOrWhiteSpace(command.LastName);
}
