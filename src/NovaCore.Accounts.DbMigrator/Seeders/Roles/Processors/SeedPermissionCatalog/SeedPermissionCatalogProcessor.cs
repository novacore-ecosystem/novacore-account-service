using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Application.Common.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;
using NovaCore.Accounts.Domain.Auth.Permissions;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Write;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Migration;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.BuildingBlock.SharedKernel.Authorization;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog;

/// <summary>
/// Applies the permission history of this service and grants its permissions to the system administrator role
/// </summary>
/// <remarks>
/// Permissions come from the dated history files, never from code; code is only compared against them.
/// </remarks>
public sealed class SeedPermissionCatalogProcessor(
    AccountsDbContext dbContext,
    ILogger<SeedPermissionCatalogProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private const string _systemGroup = "system";

    public override string Name => RoleSeederKeys.SeedPermissionCatalog;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var catalog = PermissionCatalogFolder.Fold(
            PermissionHistoryLoader.Load(PermissionHistoryLoader.SeedsFolder));
        PermissionCatalogVerifier.Verify(catalog, GetDeclaredKeys());

        var present = catalog.Present.Values
            .Select(x => new PermissionCatalogEntry(
                x.Key,
                x.Group,
                x.Providers));
        var change = new PermissionCatalogChange(
            [.. present],
            [.. catalog.Removed]);
        var result = await new PermissionCatalogWriteService(dbContext).ApplyAsync(
            change,
            ct);

        logger.LogInformation(
            "Permission catalog applied: {Created} created, {Activated} activated, {Deprecated} deprecated, {Deleted} deleted",
            result.Created,
            result.Activated,
            result.Deprecated,
            result.Deleted);

        var grantable = catalog.Present.Values
            .Where(x => x.Group != _systemGroup)
            .Select(x => x.Key);
        await GrantAsync(
            SystemRoles.SystemAdmin,
            [.. grantable],
            ct);
    }

    /// <summary>
    /// Lists the permission keys declared in code, root bypass included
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
    /// Grants the missing permissions to a role
    /// </summary>
    /// <param name="roleCode">Role code</param>
    /// <param name="keys">Permission keys</param>
    private async Task GrantAsync(
        string roleCode,
        string[] keys,
        CancellationToken ct)
    {
        var code = RoleCode.Create(roleCode);
        var role = await dbContext.Roles.FirstOrDefaultAsync(
            x => x.Code == code,
            ct);
        if (role is null) return;

        var definitions = (await dbContext.PermissionDefinitions.ToListAsync(ct)).ToDictionary(x => x.Key.Value);
        var roleKey = role.Id.ToString();
        var granted = await dbContext.PermissionGrants
            .Where(x => x.ProviderName == PermissionProviderName.Role && x.ProviderKey == roleKey)
            .Select(x => x.PermissionDefinitionId)
            .ToListAsync(ct);

        var missing = keys
            .Select(k => definitions[k])
            .Where(d => !granted.Contains(d.Id));
        foreach (var definition in missing)
            dbContext.PermissionGrants.Add(PermissionGrant.Create(
                definition,
                PermissionProviderName.Role,
                roleKey));

        await dbContext.SaveChangesAsync(ct);
    }
}
