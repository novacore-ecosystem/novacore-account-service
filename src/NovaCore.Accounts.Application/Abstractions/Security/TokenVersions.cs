namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// The versions that decide whether an access token is still current
/// </summary>
/// <param name="AppId">App the token was issued for; null for the platform</param>
/// <param name="TenantConfig">Version of the tenant configuration; 0 outside a tenant</param>
/// <param name="AppScope">Version of the permission scope of the tenant on the app; 0 when none</param>
/// <param name="Auth">Version of what the account may do</param>
public sealed record TokenVersions(
    Guid? AppId,
    int TenantConfig,
    int AppScope,
    int Auth);
