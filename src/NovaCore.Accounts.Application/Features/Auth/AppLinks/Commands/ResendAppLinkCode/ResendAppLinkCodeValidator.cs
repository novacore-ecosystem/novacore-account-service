namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ResendAppLinkCode;

public sealed class ResendAppLinkCodeValidator : AbstractValidator<ResendAppLinkCodeCommand>
{
    public ResendAppLinkCodeValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty();
    }
}
