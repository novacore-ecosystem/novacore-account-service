using Microsoft.EntityFrameworkCore;

using NovaCore.Accounts.Application.Common;
using NovaCore.Accounts.Domain.Auth.Roles;
using NovaCore.Accounts.Domain.Auth.ValueObjects;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Factories;
using NovaCore.BuildingBlock.Migration.Processors;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedSystemRoles;

/// <summary>
/// Creates the roles the platform relies on; existing ones are left untouched
/// </summary>
public sealed class SeedSystemRolesProcessor(
    AccountsDbContext dbContext,
    ILogger<SeedSystemRolesProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private static readonly (string Code, string Name, string Description, bool IsStatic, bool IsDefault)[] _roles =
    [
        (SystemRoles.SystemAdmin, "System administrator", "Supports the root account across the ecosystem", true, false),
        (SystemRoles.User, "User", "Default role of registered accounts", true, true),
        (SystemRoles.Operator, "Operator", "Runs the platform: tenant catalog, apps and dead letters, never tenant data", true, false),
    ];

    public override string Name => RoleSeederKeys.SeedSystemRoles;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var existing = (await dbContext.Roles
            .Select(x => x.Code)
            .ToListAsync(ct))
            .Select(x => x.Value)
            .ToHashSet();
        var missingRoles = _roles.Where(x => !existing.Contains(x.Code));
        foreach (var (code, name, description, isStatic, isDefault) in missingRoles)
        {
            dbContext.Roles.Add(Role.Create(
                name,
                RoleCode.Create(code),
                description,
                isStatic,
                isDefault));
            logger.LogInformation("Seeded role {Code}", code);
        }

        await dbContext.SaveChangesAsync(ct);
        var operatorRoleGrants = PermissionServiceFactory.CreateOperatorRoleGrants(dbContext);
        await operatorRoleGrants.SyncAsync(ct);
    }
}
