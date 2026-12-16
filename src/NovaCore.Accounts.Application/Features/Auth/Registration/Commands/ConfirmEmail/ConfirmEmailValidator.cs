namespace NovaCore.Accounts.Application.Features.Auth.Registration.Commands.ConfirmEmail;

public sealed class ConfirmEmailValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty();
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(20);
    }
}
