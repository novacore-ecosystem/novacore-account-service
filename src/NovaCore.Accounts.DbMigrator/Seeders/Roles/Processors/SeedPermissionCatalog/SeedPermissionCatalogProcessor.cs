using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.BuildingBlock.SharedKernel.Authorization;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog;

/// <summary>
/// Applies the permission history of this service and grants its permissions to the system administrator role.
/// </summary>
/// <remarks>
/// Permissions come from the dated history files, never from code; code is only compared against them. A dropped permission that someone still holds is deprecated, otherwise it is deleted. A permission that appears again is activated.
/// </remarks>
public sealed class SeedPermissionCatalogProcessor(
    AccountsDbContext dbContext,
    ILogger<SeedPermissionCatalogProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private const string _historyFolder = "PermissionHistory";
    private const string _systemGroup = "system";

    public override string Name => RoleSeederKeys.SeedPermissionCatalog;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var catalog = PermissionCatalogFolder.Fold(
            PermissionHistoryLoader.Load(Path.Combine(AppContext.BaseDirectory, _historyFolder)));

        PermissionCatalogVerifier.Verify(catalog, GetDeclaredKeys());

        var groups = await EnsureGroupsAsync(catalog.Present.Values.Select(x => x.Group), ct);
        var definitions = await ApplyPresentAsync(catalog, groups, ct);

        await ApplyRemovedAsync(catalog.Removed, ct);
        await GrantAsync(
            SystemRoles.SystemAdmin,
            [.. catalog.Present.Values.Where(x => x.Group != _systemGroup).Select(x => x.Key)],
            definitions,
            ct);
    }

    /// <summary>
    /// Lists the permission keys declared in code, root bypass included.
    /// </summary>
    /// <returns>A collection of keys</returns>
    private static IEnumerable<string> GetDeclaredKeys()
        => typeof(AccountsPermissions)
            .GetNestedTypes()
            .SelectMany(x => x.GetFields())
            .Where(x => x.IsLiteral)
            .Select(x => (string)x.GetRawConstantValue()!)
            .Append(Permissions.Root);

    /// <summary>
    /// Creates the missing groups.
    /// </summary>
    /// <param name="codes">Group codes</param>
    /// <returns>Group ids by code</returns>
    private async Task<Dictionary<string, Guid>> EnsureGroupsAsync(
        IEnumerable<string> codes,
        CancellationToken ct)
    {
        var existing = (await dbContext.PermissionGroups.ToListAsync(ct)).ToDictionary(x => x.Code.Value, x => x.Id);
        var order = existing.Count;

        foreach (var code in codes.Distinct().Where(x => !existing.ContainsKey(x)))
        {
            var group = PermissionGroup.Create(PermissionGroupCode.Create(code), order++);

            dbContext.PermissionGroups.Add(group);
            existing[code] = group.Id;
        }

        await dbContext.SaveChangesAsync(ct);

        return existing;
    }

    /// <summary>
    /// Creates the missing permissions and activates the ones that came back.
    /// </summary>
    /// <param name="catalog">Folded history</param>
    /// <param name="groups">Group ids by code</param>
    /// <returns>Permissions by key</returns>
    private async Task<Dictionary<string, PermissionDefinition>> ApplyPresentAsync(
        PermissionCatalog catalog,
        Dictionary<string, Guid> groups,
        CancellationToken ct)
    {
        var existing = (await dbContext.PermissionDefinitions.ToListAsync(ct)).ToDictionary(x => x.Key.Value);

        foreach (var entry in catalog.Present.Values)
        {
            if (existing.TryGetValue(entry.Key, out var definition))
            {
                if (definition.Status == PermissionDefinitionStatus.Deprecated)
                    definition.Activate();

                continue;
            }

            definition = PermissionDefinition.Create(
                PermissionKey.Create(entry.Key),
                groups[entry.Group],
                ToProviders(entry.Providers),
                isSystemPermission: true);

            dbContext.PermissionDefinitions.Add(definition);
            existing[entry.Key] = definition;
            logger.LogInformation("Seeded permission {Key}", entry.Key);
        }

        await dbContext.SaveChangesAsync(ct);

        return existing;
    }

    /// <summary>
    /// Deprecates dropped permissions that are still held and deletes the others.
    /// </summary>
    /// <param name="removedKeys">Keys the history dropped</param>
    private async Task ApplyRemovedAsync(
        IReadOnlySet<string> removedKeys,
        CancellationToken ct)
    {
        var definitions = (await dbContext.PermissionDefinitions.ToListAsync(ct))
            .Where(x => removedKeys.Contains(x.Key.Value))
            .ToList();

        foreach (var definition in definitions)
        {
            var held = await dbContext.PermissionGrants.AnyAsync(x => x.PermissionDefinitionId == definition.Id, ct);

            if (held)
            {
                definition.Deprecate();
                logger.LogInformation("Deprecated permission {Key}", definition.Key.Value);
            }
            else
            {
                dbContext.PermissionDefinitions.Remove(definition);
                logger.LogInformation("Deleted permission {Key}", definition.Key.Value);
            }
        }

        await dbContext.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Converts provider names to flags.
    /// </summary>
    /// <param name="providers">Provider names</param>
    /// <returns>The combined flags</returns>
    private static PermissionProviderName ToProviders(string[] providers)
        => providers.Aggregate(
            PermissionProviderName.None,
            (flags, name) => flags | Enum.Parse<PermissionProviderName>(name, ignoreCase: true));

    /// <summary>
    /// Grants the missing permissions to a role.
    /// </summary>
    /// <param name="roleCode">Role code</param>
    /// <param name="keys">Permission keys</param>
    /// <param name="definitions">Permissions by key</param>
    private async Task GrantAsync(
        string roleCode,
        string[] keys,
        Dictionary<string, PermissionDefinition> definitions,
        CancellationToken ct)
    {
        var code = RoleCode.Create(roleCode);
        var role = await dbContext.Roles.FirstOrDefaultAsync(x => x.Code == code, ct);

        if (role is null) return;

        var roleKey = role.Id.ToString();
        var granted = await dbContext.PermissionGrants
            .Where(x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey)
            .Select(x => x.PermissionDefinitionId)
            .ToListAsync(ct);

        foreach (var definition in keys.Select(k => definitions[k]).Where(d => !granted.Contains(d.Id)))
            dbContext.PermissionGrants.Add(PermissionGrant.Create(
                definition,
                PermissionProviderName.Role,
                roleKey));

        await dbContext.SaveChangesAsync(ct);
    }
}
