using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SetRolePermissions;

public sealed class SetRolePermissionsHandler(IRoleWriteService roleWriteService) : ICommandHandler<SetRolePermissionsCommand>
{
    public async Task Handle(
        SetRolePermissionsCommand request,
        CancellationToken ct = default)
    {
        await roleWriteService.ReplacePermissionsAsync(
            request.Id,
            [.. request.Permissions.Distinct()],
            ct);
    }
}
