namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ChangeAppPassword;

public sealed class ChangeAppPasswordValidator : AbstractValidator<ChangeAppPasswordCommand>
{
    public ChangeAppPasswordValidator()
    {
        RuleFor(x => x.NewPassword)
            .MinimumLength(8)
            .MaximumLength(200)
            .When(x => x.NewPassword is not null);
    }
}
