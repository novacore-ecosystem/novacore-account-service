using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

namespace NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;

public sealed class SeedAppRolesHandler(
    IAppRoleSeeder appRoleSeeder) : ICommandHandler<SeedAppRolesCommand>
{
    public Task Handle(
        SeedAppRolesCommand request,
        CancellationToken ct = default)
        => appRoleSeeder.SeedAsync(
            request.AppId,
            StaticRoleSeeds.All,
            ct);
}
