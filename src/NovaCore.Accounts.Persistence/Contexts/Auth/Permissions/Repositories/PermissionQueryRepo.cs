using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Application.Features.Auth.Roles.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;

public sealed class PermissionQueryRepo(
    AccountsDbContext dbContext) : IPermissionQueryRepository, IPersistenceService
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

    public async Task<PermissionCatalogChange> GetCatalogAsync(CancellationToken ct = default)
    {
        var items = await dbContext.PermissionDefinitions
            .AsNoTracking()
            .Where(x => x.Status == PermissionDefinitionStatus.Active)
            .Join(
                dbContext.PermissionGroups,
                definition => definition.PermissionGroupId,
                group => group.Id,
                (definition, group) => new
                {
                    definition.Key,
                    GroupCode = group.Code,
                    definition.AllowedProviders,
                })
            .ToListAsync(ct);

        var entries = items
            .OrderBy(x => x.Key.Value)
            .Select(x => new PermissionCatalogEntry(
                x.Key.Value,
                x.GroupCode.Value,
                x.AllowedProviders.ToString().Split(", ")));

        return new PermissionCatalogChange([.. entries], []);
    }
}
