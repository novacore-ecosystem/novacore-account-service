namespace NovaCore.Accounts.Application.Features.Auth.AppLinks.Commands.LinkApp;

public sealed class LinkAppValidator : AbstractValidator<LinkAppCommand>
{
    public LinkAppValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.AppPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(200);

        RuleFor(x => x.IpAddress)
            .NotEmpty();
    }
}
