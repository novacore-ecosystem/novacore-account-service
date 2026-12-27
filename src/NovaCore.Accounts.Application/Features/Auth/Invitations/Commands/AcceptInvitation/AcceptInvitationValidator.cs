namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.AcceptInvitation;

public sealed class AcceptInvitationValidator : AbstractValidator<AcceptInvitationCommand>
{
    public AcceptInvitationValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Password)
            .MinimumLength(8)
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.Password));
    }
}
