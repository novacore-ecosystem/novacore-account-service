namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;

public sealed record PermissionEntry(
    string Key,
    string Group,
    string[] Providers);
