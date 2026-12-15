namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

public sealed record PermissionHistoryFile(
    string Name,
    PermissionEntry[] Added,
    string[] Removed);
