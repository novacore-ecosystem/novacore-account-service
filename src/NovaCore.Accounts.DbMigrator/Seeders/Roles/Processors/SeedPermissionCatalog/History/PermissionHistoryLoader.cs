using System.Text.Json;
using System.Text.RegularExpressions;

namespace NovaCore.Accounts.DbMigrator.Seeders.Roles.Processors.SeedPermissionCatalog.History;

/// <summary>
/// Reads the history files of a folder.
/// </summary>
/// <remarks>
/// A file is named yyyyMMddHHmmss_name.json; any other name in the folder is an error.
/// </remarks>
public static partial class PermissionHistoryLoader
{
    private static readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Loads every file of a folder.
    /// </summary>
    /// <param name="directory">Folder with the files</param>
    /// <returns>Files in name order</returns>
    public static PermissionHistoryFile[] Load(string directory)
    {
        if (!Directory.Exists(directory))
            throw new InvalidOperationException($"Permission history folder '{directory}' does not exist.");

        var files = Directory.EnumerateFiles(directory, "*.json")
            .Select(Read)
            .OrderBy(x => x.Name, StringComparer.Ordinal);

        return [.. files];
    }

    /// <summary>
    /// Reads one file.
    /// </summary>
    /// <param name="path">Path of the file</param>
    /// <returns>The file</returns>
    private static PermissionHistoryFile Read(string path)
    {
        var name = Path.GetFileName(path);

        if (!NamePattern().IsMatch(name))
            throw new InvalidOperationException($"Permission history file '{name}' must be named yyyyMMddHHmmss_name.json.");

        var content = JsonSerializer.Deserialize<FileContent>(File.ReadAllText(path), _options)
            ?? throw new InvalidOperationException($"Permission history file '{name}' is empty.");

        return new PermissionHistoryFile(
            name,
            content.Added ?? [],
            content.Removed ?? []);
    }

    [GeneratedRegex(@"^\d{14}_[a-z0-9\-]+\.json$")]
    private static partial Regex NamePattern();

    private sealed record FileContent(
        PermissionEntry[]? Added,
        string[]? Removed);
}
