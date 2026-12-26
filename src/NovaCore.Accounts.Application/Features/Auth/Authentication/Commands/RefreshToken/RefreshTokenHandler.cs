using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.RefreshToken;

public sealed class RefreshTokenHandler(
    IRefreshTokenReadService refreshTokenReadService,
    IAccountReadService accountReadService,
    ISessionWriteService sessionWriteService,
    IAccessTokenIssuer accessTokenIssuer,
    ITenantPermissionScope tenantScope,
    ITokenVersionService tokenVersions,
    ICurrentApp currentApp,
    IRefreshTokenFactory refreshTokenFactory,
    IOptions<AuthSettings> options) : ICommandHandler<RefreshTokenCommand, AuthTokensResult>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task<AuthTokensResult> Handle(
        RefreshTokenCommand request,
        CancellationToken ct = default)
    {
        var stored = await refreshTokenReadService.FindByHashAsync(
            refreshTokenFactory.Hash(request.RefreshToken),
            ct);
        if (stored is null || !stored.IsUsable)
            throw new UnauthorizedException("Invalid refresh token.");

        var account = await accountReadService.FindByIdAsync(
            stored.AccountId,
            ct);
        if (account is null || !account.CanSignIn())
            throw new UnauthorizedException("Invalid refresh token.");

        var appId = await currentApp.GetAppIdAsync(ct);
        var effective = await accountReadService.GetEffectivePermissionsAsync(
            account.Id,
            appId,
            ct);
        var permissions = await tenantScope.LimitAsync(effective, ct);
        var versions = await tokenVersions.ForAccountAsync(account, ct);
        var accessToken = accessTokenIssuer.Issue(account, permissions, versions);
        var refreshToken = refreshTokenFactory.Create();
        var refreshExpiresAt = DateTime.UtcNow.Add(
            _settings.RefreshTokenLifetime);

        await sessionWriteService.RotateAsync(
            stored.Id,
            accessToken.JwtId,
            refreshToken.Hash,
            refreshExpiresAt,
            ct);

        return new AuthTokensResult(
            accessToken.Value,
            accessToken.ExpiresAt,
            refreshToken.Value,
            refreshExpiresAt);
    }
}
