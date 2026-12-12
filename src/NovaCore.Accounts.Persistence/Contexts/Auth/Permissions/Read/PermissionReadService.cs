using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Read;

public sealed class PermissionReadService(AccountsDbContext dbContext) : IPermissionReadService, IPersistenceService
{
    public Task<PermissionDto[]> ListAsync(CancellationToken ct = default)
        => dbContext.PermissionDefinitions
            .AsNoTracking()
            .Join(
                dbContext.PermissionGroups,
                definition => definition.PermissionGroupId,
                group => group.Id,
                (definition, group) => new PermissionDto(
                    definition.Key.Value,
                    group.Code.Value,
                    definition.Status.ToString()))
            .OrderBy(x => x.Key)
            .ToArrayAsync(ct);
}
