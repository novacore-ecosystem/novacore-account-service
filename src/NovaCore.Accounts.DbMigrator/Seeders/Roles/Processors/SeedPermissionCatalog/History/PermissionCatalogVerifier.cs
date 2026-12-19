using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;

/// <summary>
/// Checks that the history agrees with the permissions declared in code
/// </summary>
public static class PermissionCatalogVerifier
{
    /// <summary>
    /// Throws when a declared key is missing from the history or the history holds a key that is not declared
    /// </summary>
    /// <param name="catalog">Folded history</param>
    /// <param name="declaredKeys">Keys declared in code</param>
    public static void Verify(
        PermissionCatalog catalog,
        IEnumerable<string> declaredKeys)
    {
        var declared = declaredKeys.ToHashSet(StringComparer.Ordinal);
        var undocumented = declared
            .Except(catalog.Present.Keys)
            .Order()
            .ToArray();
        var stale = catalog.Present
            .Keys
            .Except(declared)
            .Order()
            .ToArray();
        if (undocumented.Length == 0 && stale.Length == 0) return;

        throw new InvalidOperationException(
            "Permission history does not match the declared permissions. "
            + $"Add a history file for: [{string.Join(", ", undocumented)}]; "
            + $"remove or add to code: [{string.Join(", ", stale)}].");
    }
}
