namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;

public sealed record PermissionHistoryFile(
    string Name,
    PermissionEntry[] Added,
    string[] Removed);
