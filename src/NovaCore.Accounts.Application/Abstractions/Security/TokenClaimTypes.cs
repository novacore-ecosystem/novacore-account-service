namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// Names of the claims that carry the versions of an access token
/// </summary>
public static class TokenClaimTypes
{
    /// <summary>App the token was issued for</summary>
    public const string AppId = "app_id";
    /// <summary>Version of the tenant configuration</summary>
    public const string TenantConfigVersion = "tcv";
    /// <summary>Version of the permission scope of the tenant on the app</summary>
    public const string AppScopeVersion = "asv";
    /// <summary>Version of what the account may do</summary>
    public const string AuthVersion = "rpv";
}
