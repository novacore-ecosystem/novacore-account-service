using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Read;

public sealed class PermissionReadService(
    AccountsDbContext dbContext) : IPermissionReadService, IPersistenceService
{
    public async Task<PermissionDto[]> ListAsync(CancellationToken ct = default)
    {
        var items = await dbContext.PermissionDefinitions
            .AsNoTracking()
            .Join(
                dbContext.PermissionGroups,
                definition => definition.PermissionGroupId,
                group => group.Id,
                (definition, group) => new
                {
                    definition.Key,
                    GroupCode = group.Code,
                    definition.Status,
                })
            .ToListAsync(ct);

        return [.. items
            .Select(x => new PermissionDto(
                x.Key.Value,
                x.GroupCode.Value,
                x.Status.ToString()))
            .OrderBy(x => x.Key)];
    }
}
