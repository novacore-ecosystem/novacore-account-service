namespace NovaCore.Accounts.Application.Features.Auth.Invitations.Commands.InviteMember;

public sealed class InviteMemberValidator : AbstractValidator<InviteMemberCommand>
{
    public InviteMemberValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100);

        RuleFor(x => x.Name)
            .MaximumLength(100);

        RuleFor(x => x.RoleIds)
            .NotNull();
    }
}
