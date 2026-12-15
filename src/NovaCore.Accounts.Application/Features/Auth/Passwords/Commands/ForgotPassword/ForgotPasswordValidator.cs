namespace NovaCore.Accounts.Application.Features.Auth.Passwords.Commands.ForgotPassword;

public sealed class ForgotPasswordValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty()
            .MaximumLength(100);
    }
}
