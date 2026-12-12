namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.IpAddress)
            .NotEmpty();
    }
}
