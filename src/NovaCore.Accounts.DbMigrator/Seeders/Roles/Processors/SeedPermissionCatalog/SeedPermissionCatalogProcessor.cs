using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.BuildingBlock.SharedKernel.Authorization;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog;

/// <summary>
/// Declares this service's permissions and grants them to the system administrator role; existing items are left untouched.
/// </summary>
public sealed class SeedPermissionCatalogProcessor(
    AccountsDbContext dbContext,
    ILogger<SeedPermissionCatalogProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private const string _systemGroup = "system";

    private const PermissionProviderName _holders = PermissionProviderName.Role | PermissionProviderName.User;

    public override string Name => RoleSeederKeys.SeedPermissionCatalog;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var keysByGroup = GetKeysByGroup();
        var groups = await EnsureGroupsAsync(keysByGroup.Keys, ct);
        var definitions = await EnsureDefinitionsAsync(keysByGroup, groups, ct);

        await GrantAsync(
            SystemRoles.SystemAdmin,
            [.. GetServiceKeys()],
            definitions,
            ct);
    }

    /// <summary>
    /// Groups the declared permission keys by the module that owns them.
    /// </summary>
    /// <returns>Keys per group code</returns>
    private static Dictionary<string, string[]> GetKeysByGroup()
    {
        var result = typeof(AccountsPermissions)
            .GetNestedTypes()
            .ToDictionary(
                x => x.Name.ToLowerInvariant(),
                x => x.GetFields()
                    .Where(f => f.IsLiteral)
                    .Select(f => (string)f.GetRawConstantValue()!)
                    .ToArray());

        result[_systemGroup] = [Permissions.Root];

        return result;
    }

    /// <summary>
    /// Lists the permission keys of this service, without the root bypass.
    /// </summary>
    /// <returns>A collection of keys</returns>
    private static IEnumerable<string> GetServiceKeys()
    {
        return GetKeysByGroup()
            .Where(x => x.Key != _systemGroup)
            .SelectMany(x => x.Value);
    }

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

        foreach (var code in codes.Where(x => !existing.ContainsKey(x)))
        {
            var group = PermissionGroup.Create(PermissionGroupCode.Create(code), order++);

            dbContext.PermissionGroups.Add(group);
            existing[code] = group.Id;
        }

        await dbContext.SaveChangesAsync(ct);

        return existing;
    }

    /// <summary>
    /// Creates the missing permissions.
    /// </summary>
    /// <param name="keysByGroup">Keys per group code</param>
    /// <param name="groups">Group ids by code</param>
    /// <returns>Permissions by key</returns>
    private async Task<Dictionary<string, PermissionDefinition>> EnsureDefinitionsAsync(
        Dictionary<string, string[]> keysByGroup,
        Dictionary<string, Guid> groups,
        CancellationToken ct)
    {
        var existing = (await dbContext.PermissionDefinitions.ToListAsync(ct)).ToDictionary(x => x.Key.Value);

        foreach (var (group, keys) in keysByGroup)
        {
            foreach (var key in keys.Where(x => !existing.ContainsKey(x)))
            {
                var definition = PermissionDefinition.Create(
                    PermissionKey.Create(key),
                    groups[group],
                    _holders,
                    isSystemPermission: true);

                dbContext.PermissionDefinitions.Add(definition);
                existing[key] = definition;
                logger.LogInformation("Seeded permission {Key}", key);
            }
        }

        await dbContext.SaveChangesAsync(ct);

        return existing;
    }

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
