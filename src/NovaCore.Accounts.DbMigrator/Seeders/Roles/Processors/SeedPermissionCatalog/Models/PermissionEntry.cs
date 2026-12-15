namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

public sealed record PermissionEntry(
    string Key,
    string Group,
    string[] Providers);
