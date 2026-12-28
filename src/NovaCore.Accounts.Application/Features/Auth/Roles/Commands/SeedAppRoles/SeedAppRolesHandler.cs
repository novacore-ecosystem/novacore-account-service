using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;

public sealed class SeedAppRolesHandler(
    IAppRoleSeeder appRoleSeeder) : ICommandHandler<SeedAppRolesCommand>
{
    public async Task Handle(
        SeedAppRolesCommand request,
        CancellationToken ct = default)
    {
        await appRoleSeeder.SeedAsync(
            request.AppId,
            StaticRoleSeeds.All,
            ct);
    }
}
