using System.Text.Json;
using System.Text.RegularExpressions;

using NovaCore.BuildingBlock.Migration;
using NovaCore.BuildingBlock.Migration.Seeds;
using NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.Models;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;

/// <summary>
/// Reads the history files of a folder
/// </summary>
/// <remarks>
/// A seed file is named yyyyMMddHHmmss_name.seed.json; any other seed file name is an error.
/// </remarks>
public static partial class PermissionHistoryLoader
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>
    /// Loads every file of a folder
    /// </summary>
    /// <param name="directory">Folder with the files</param>
    /// <returns>Files in name order</returns>
    public static string SeedsFolder => Path.GetFullPath(
        Path.Combine(
            SeedFiles.DirectoryOf(typeof(PermissionHistoryLoader)),
            "..",
            "Seeds"));

    public static PermissionHistoryFile[] Load(string directory)
    {
        if (!Directory.Exists(directory))
            throw new InvalidOperationException($"Permission history folder '{directory}' does not exist.");

        var files = SeedFiles.Resolve(directory)
            .Select(Read)
            .OrderBy(x => x.Name, StringComparer.Ordinal);

        return [.. files];
    }

    /// <summary>
    /// Reads one file
    /// </summary>
    /// <param name="file">Seed file</param>
    /// <returns>The file</returns>
    private static PermissionHistoryFile Read(SeedFile file)
    {
        var name = file.Key;
        if (!NamePattern().IsMatch(name))
            throw new InvalidOperationException($"Permission history file '{name}' must be named yyyyMMddHHmmss_name.seed.json.");

        var content = JsonSerializer.Deserialize<FileContent>(
            File.ReadAllText(file.Path),
            _options)
            ?? throw new InvalidOperationException($"Permission history file '{name}' is empty.");

        return new PermissionHistoryFile(
            name,
            content.Added ?? [],
            content.Removed ?? []);
    }

    [GeneratedRegex(@"^\d{14}_[a-z0-9\-]+$")]
    private static partial Regex NamePattern();

    private sealed record FileContent(
        PermissionEntry[]? Added,
        string[]? Removed);
}
