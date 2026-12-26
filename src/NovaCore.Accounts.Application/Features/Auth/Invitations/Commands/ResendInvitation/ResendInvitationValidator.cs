namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.ResendInvitation;

public sealed class ResendInvitationValidator : AbstractValidator<ResendInvitationCommand>
{
    public ResendInvitationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
