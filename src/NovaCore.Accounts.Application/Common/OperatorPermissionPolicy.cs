namespace NovaCore.Accounts.Application.Common;

/// <summary>
/// Decides which permissions the operator role receives
/// </summary>
/// <remarks>
/// Operators run the platform: tenant catalog, apps and dead letters. Data the tenants operate is never included.
/// </remarks>
public static class OperatorPermissionPolicy
{
    private static readonly string[] _prefixes = ["tenant:", "app:"];
    private const string _deadLetterMarker = "-dead-letter:";

    /// <summary>
    /// Whether the operator role holds a permission
    /// </summary>
    /// <param name="key">Permission key</param>
    /// <returns>True when the operator role holds it</returns>
    public static bool Includes(string key)
    {
        var isPlatformKey = _prefixes.Any(x => key.StartsWith(x, StringComparison.Ordinal));
        var isDeadLetterKey = key.Contains(_deadLetterMarker, StringComparison.Ordinal);

        return isPlatformKey || isDeadLetterKey;
    }
}
