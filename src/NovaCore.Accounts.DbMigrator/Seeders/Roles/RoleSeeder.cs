using Microsoft.Extensions.Logging;

using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedSystemRoles;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles;

/// <summary>
/// Seeds the system roles, the permission catalog and what the roles grant
/// </summary>
public sealed class RoleSeeder(
    AccountsDbContext dbContext,
    ILoggerFactory loggerFactory) : SeederBase<SeederOptions>
{
    public override string Name => RoleSeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        await RunProcessorAsync(
            new SeedSystemRolesProcessor(
                dbContext,
                loggerFactory.CreateLogger<SeedSystemRolesProcessor>()),
            ct);
        await RunProcessorAsync(
            new SeedPermissionCatalogProcessor(
                dbContext,
                loggerFactory.CreateLogger<SeedPermissionCatalogProcessor>()),
            ct);
    }
}
