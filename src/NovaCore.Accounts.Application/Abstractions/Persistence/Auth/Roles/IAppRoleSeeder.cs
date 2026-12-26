using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Roles;

public interface IAppRoleSeeder
{
    /// <summary>
    /// Creates the static roles an app starts with; roles that already exist are left as they are
    /// </summary>
    /// <param name="appId">App id</param>
    /// <param name="roles">Roles to create</param>
    Task SeedAsync(
        Guid appId,
        IReadOnlyCollection<StaticRoleSeed> roles,
        CancellationToken ct = default);
}
