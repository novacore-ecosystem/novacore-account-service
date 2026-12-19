using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;

/// <summary>
/// Folds the history files into the permissions that exist and the ones that were dropped
/// </summary>
/// <remarks>
/// Files apply in name order and the last word on a key wins, so a key removed and added again stays present.
/// </remarks>
public static class PermissionCatalogFolder
{
    /// <summary>
    /// Folds the files
    /// </summary>
    /// <param name="files">History files</param>
    /// <returns>The catalog</returns>
    public static PermissionCatalog Fold(
        IEnumerable<PermissionHistoryFile> files)
    {
        Dictionary<string, PermissionEntry> present = new(
            StringComparer.Ordinal);
        HashSet<string> removed = new(StringComparer.Ordinal);

        var orderedFiles = files.OrderBy(x => x.Name, StringComparer.Ordinal);
        foreach (var file in orderedFiles)
        {
            foreach (var entry in file.Added)
            {
                present[entry.Key] = entry;
                removed.Remove(entry.Key);
            }

            foreach (var key in file.Removed)
            {
                present.Remove(key);
                removed.Add(key);
            }
        }

        return new PermissionCatalog(present, removed);
    }
}
