using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;
using NovaCore.BuildingBlock.SharedKernel.Authorization;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Write;

public sealed class PermissionCatalogWriteService(AccountsDbContext dbContext)
    : IPermissionCatalogWriteService, IPersistenceService
{
    public async Task<PermissionCatalogResult> ApplyAsync(
        PermissionCatalogChange change,
        CancellationToken ct = default)
    {
        var groups = await EnsureGroupsAsync(
            change.Present.Select(x => x.Group),
            ct);
        var existing = (await dbContext.PermissionDefinitions.ToListAsync(ct)).ToDictionary(x => x.Key.Value);

        var created = 0;
        var activated = 0;

        foreach (var entry in change.Present)
        {
            if (existing.TryGetValue(entry.Key, out var definition))
            {
                if (definition.Status != PermissionDefinitionStatus.Deprecated) continue;

                definition.Activate();
                activated++;
                continue;
            }

            dbContext.PermissionDefinitions.Add(PermissionDefinition.Create(
                PermissionKey.Create(entry.Key),
                groups[entry.Group],
                ToProviders(entry.Providers),
                isSystemPermission: true));
            created++;
        }

        var (deprecated, deleted) = await DropAsync(
            change.Removed,
            existing,
            ct);

        await dbContext.SaveChangesAsync(ct);

        return new PermissionCatalogResult(
            created,
            activated,
            deprecated,
            deleted);
    }

    /// <summary>
    /// Creates the missing groups
    /// </summary>
    /// <param name="codes">Group codes</param>
    /// <returns>Group ids by code</returns>
    private async Task<Dictionary<string, Guid>> EnsureGroupsAsync(
        IEnumerable<string> codes,
        CancellationToken ct)
    {
        var existing = (await dbContext.PermissionGroups.ToListAsync(ct)).ToDictionary(
            x => x.Code.Value,
            x => x.Id);
        var order = existing.Count;

        var missingCodes = codes
            .Distinct()
            .Where(x => !existing.ContainsKey(x));
        foreach (var code in missingCodes)
        {
            var group = PermissionGroup.Create(
                PermissionGroupCode.Create(code),
                order++);
            dbContext.PermissionGroups.Add(group);
            existing[code] = group.Id;
        }

        return existing;
    }

    /// <summary>
    /// Deprecates dropped keys that are still held and deletes the others
    /// </summary>
    /// <param name="removedKeys">Keys that were dropped</param>
    /// <param name="existing">Definitions by key</param>
    /// <returns>Number deprecated and number deleted</returns>
    private async Task<(int Deprecated, int Deleted)> DropAsync(
        string[] removedKeys,
        Dictionary<string, PermissionDefinition> existing,
        CancellationToken ct)
    {
        var deprecated = 0;
        var deleted = 0;

        foreach (var key in removedKeys)
        {
            if (!existing.TryGetValue(key, out var definition)) continue;

            if (await dbContext.PermissionGrants.AnyAsync(x => x.PermissionDefinitionId == definition.Id, ct))
            {
                if (definition.Status == PermissionDefinitionStatus.Deprecated) continue;

                definition.Deprecate();
                deprecated++;
            }
            else
            {
                dbContext.PermissionDefinitions.Remove(definition);
                deleted++;
            }
        }

        return (deprecated, deleted);
    }

    /// <summary>
    /// Converts provider names to flags
    /// </summary>
    /// <param name="providers">Provider names</param>
    /// <returns>The combined flags</returns>
    private static PermissionProviderName ToProviders(string[] providers)
        => providers.Aggregate(
            PermissionProviderName.None,
            (flags, name) => flags | Enum.Parse<PermissionProviderName>(
                name,
                ignoreCase: true));
}
