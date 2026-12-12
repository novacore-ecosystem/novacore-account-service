namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.TranslateRole;

public sealed class TranslateRoleValidator : AbstractValidator<TranslateRoleCommand>
{
    public TranslateRoleValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.LanguageCode)
            .NotEmpty()
            .MaximumLength(10);

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(500);
    }
}
