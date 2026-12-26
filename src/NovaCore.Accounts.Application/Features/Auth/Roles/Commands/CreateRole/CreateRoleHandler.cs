using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.CreateRole;

public sealed class CreateRoleHandler(
    IRoleReadService roleReadService,
    IRoleWriteService roleWriteService,
    IPrivilegeGuard privilegeGuard,
    ICurrentApp currentApp) : ICommandHandler<CreateRoleCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateRoleCommand request,
        CancellationToken ct = default)
    {
        if (request.IsDefault)
            privilegeGuard.EnsureHolds(AccountsPermissions.Role.SetDefault);

        if (request.IsStatic)
            privilegeGuard.EnsureRoot("create a static role");

        var code = RoleCode.Create(request.Code);
        var existingId = await roleReadService.FindIdByCodeAsync(
            code.Value,
            ct);
        if (existingId is not null)
            throw new ConflictException($"Role \"{code.Value}\" already exists.");

        var appId = await currentApp.GetAppIdAsync(ct);
        var role = Role.Create(
            request.Name,
            code,
            request.Description,
            isStatic: request.IsStatic,
            isDefault: request.IsDefault,
            appId: appId);
        await roleWriteService.AddAsync(role, ct);

        return role.Id;
    }
}
