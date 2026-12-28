using NovaCore.Accounts.Application.Features.Auth.Permissions.Services;
using NovaCore.Accounts.Persistence.Contexts.Auth.Permissions.Repositories;
using NovaCore.Accounts.Persistence.Contexts.Auth.Roles.Repositories;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.Accounts.Persistence.Engine.UnitOfWork;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Factories;

/// <summary>
/// Builds the permission services on the database a seeder is working on
/// </summary>
internal static class PermissionServiceFactory
{
    /// <summary>
    /// Service that keeps the operator role in step with the catalog
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <returns>The service</returns>
    public static OperatorRoleGrants CreateOperatorRoleGrants(AccountsDbContext dbContext)
        => new(
            new RoleRepo(dbContext),
            new PermissionDefinitionRepo(dbContext),
            new PermissionGrantRepo(dbContext),
            new AccountsUnitOfWork(dbContext));

    /// <summary>
    /// Service that applies permission catalog changes
    /// </summary>
    /// <param name="dbContext">Accounts context</param>
    /// <returns>The service</returns>
    public static PermissionCatalogWriteService CreateCatalogWriteService(AccountsDbContext dbContext)
        => new(
            new PermissionDefinitionRepo(dbContext),
            new PermissionGroupRepo(dbContext),
            new PermissionGrantRepo(dbContext),
            CreateOperatorRoleGrants(dbContext),
            new AccountsUnitOfWork(dbContext));
}
