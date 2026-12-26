namespace NovaCore.Accounts.Infrastructure.Tenancy;

/// <summary>
/// Reserved tenant setting keys that carry the permission scope of one app
/// </summary>
internal static class PermissionSettingKeys
{
    /// <summary>
    /// Gets the key of the switch that turns the scope of an app on
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The setting key</returns>
    internal static string BoundaryEnabled(Guid appId) => $"Permissions:{appId:D}:Boundary:Enabled";

    /// <summary>
    /// Gets the key of the permission keys in the scope of an app
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The setting key</returns>
    internal static string BoundaryKeys(Guid appId) => $"Permissions:{appId:D}:Boundary:Keys";

    /// <summary>
    /// Gets the key of the scope version of an app
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The setting key</returns>
    internal static string Version(Guid appId) => $"Permissions:{appId:D}:Version";
}
