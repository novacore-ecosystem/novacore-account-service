namespace NovaCore.Accounts.Application.Common;

/// <summary>
/// Decides which permissions the operator role receives
/// </summary>
/// <remarks>
/// Operators run the platform: tenant catalog, apps and dead letters. Data the tenants operate is never included.
/// </remarks>
public static class OperatorPermissionPolicy
{
    private const string _platformPrefix = "tenant-service:";
    private const string _deadLetterMarker = ":dead-letters:";

    /// <summary>
    /// Whether the operator role holds a permission
    /// </summary>
    /// <param name="key">Permission key</param>
    /// <returns>True when the operator role holds it</returns>
    public static bool Includes(string key)
    {
        var isPlatformKey = key.StartsWith(_platformPrefix, StringComparison.Ordinal);
        var isDeadLetterKey = key.Contains(_deadLetterMarker, StringComparison.Ordinal);

        return isPlatformKey || isDeadLetterKey;
    }
}
