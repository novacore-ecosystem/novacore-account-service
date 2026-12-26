namespace NovaCore.Accounts.Application.Features.Members.Commands.ChangeMemberRoles;

public sealed class ChangeMemberRolesValidator : AbstractValidator<ChangeMemberRolesCommand>
{
    public ChangeMemberRolesValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Grant)
            .NotNull();

        RuleFor(x => x.Revoke)
            .NotNull();

        RuleFor(x => x)
            .Must(x => !x.Grant.Intersect(x.Revoke).Any())
            .When(x => x.Grant is not null && x.Revoke is not null)
            .WithMessage("A role cannot be granted and revoked in one request.");
    }
}
