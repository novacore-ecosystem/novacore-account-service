using System.Security.Claims;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.Infrastructure.Security;

/// <summary>
/// Rejects an access token that is older than the current versions
/// </summary>
/// <remarks>
/// A token newer than what this instance has cached is accepted. A token without the version claims counts as the oldest.
/// </remarks>
public sealed class TokenVersionValidator(
    ITokenVersionService versions,
    ICurrentApp currentApp)
{
    /// <summary>
    /// Fails when the token is outdated or was issued for another app
    /// </summary>
    /// <param name="user">Authenticated user of the request</param>
    public async Task EnsureCurrentAsync(
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        var idText = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var hasAccount = Guid.TryParse(idText, out var accountId);
        if (!hasAccount) return;

        var tokenAppText = user.FindFirstValue(TokenClaimTypes.AppId);
        Guid? tokenApp = Guid.TryParse(tokenAppText, out var parsedApp)
            ? parsedApp
            : null;

        var requestApp = await currentApp.GetAppIdAsync(ct);
        var isOtherApp = tokenApp is not null
            && requestApp is not null
            && tokenApp != requestApp;
        if (isOtherApp)
            throw new UnauthorizedException("The access token was issued for another app.");

        var current = await versions.CurrentAsync(accountId, ct);

        var isTenantToken = user.FindFirst(AppClaimTypes.TenantId) is not null;
        var isOutdated = ReadVersion(user, TokenClaimTypes.AuthVersion) < current.Auth
            || (isTenantToken && ReadVersion(user, TokenClaimTypes.TenantConfigVersion) < current.TenantConfig)
            || (isTenantToken && tokenApp is not null && ReadVersion(user, TokenClaimTypes.AppScopeVersion) < current.AppScope);
        if (isOutdated)
            throw new UnauthorizedException("The access token is outdated; sign in again or refresh it.");
    }

    /// <summary>
    /// Reads a version claim
    /// </summary>
    /// <param name="user">Authenticated user</param>
    /// <param name="claimType">Claim type</param>
    /// <returns>The version, 0 when missing</returns>
    private static int ReadVersion(
        ClaimsPrincipal user,
        string claimType)
        => int.TryParse(user.FindFirstValue(claimType), out var version)
            ? version
            : 0;
}
