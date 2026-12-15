namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

public sealed record PermissionCatalog(
    IReadOnlyDictionary<string, PermissionEntry> Present,
    IReadOnlySet<string> Removed);
