namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.CreateFirstAdmin;

public sealed class CreateFirstAdminValidator : AbstractValidator<CreateFirstAdminCommand>
{
    public CreateFirstAdminValidator()
    {
        RuleFor(x => x.AppId)
            .NotEmpty();

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Name)
            .MaximumLength(200);
    }
}
