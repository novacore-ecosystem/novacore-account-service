namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.ConfirmAppLink;

public sealed class ConfirmAppLinkValidator : AbstractValidator<ConfirmAppLinkCommand>
{
    public ConfirmAppLinkValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty();
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(20);
    }
}
