namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;

public sealed class SetRolePermissionsValidator : AbstractValidator<SetRolePermissionsCommand>
{
    public SetRolePermissionsValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Permissions).NotNull();

        RuleForEach(x => x.Permissions)
            .NotEmpty()
            .MaximumLength(200);
    }
}
