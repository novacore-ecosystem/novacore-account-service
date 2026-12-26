using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.Messages;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;

public sealed class LoginHandler(
    IAccountReadService accountReadService,
    IAccountAppReadService accountAppReadService,
    IClientSettingsReader clientSettingsReader,
    ISessionWriteService sessionWriteService,
    IPasswordService passwordService,
    IAuthAttemptGuard attemptGuard,
    IAccessTokenIssuer accessTokenIssuer,
    ITenantPermissionScope tenantScope,
    ITokenVersionService tokenVersions,
    IRefreshTokenFactory refreshTokenFactory,
    IOptions<AuthSettings> options) : ICommandHandler<LoginCommand, AuthTokensResult>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task<AuthTokensResult> Handle(
        LoginCommand request,
        CancellationToken ct = default)
    {
        var settings = await clientSettingsReader.GetAsync(
            request.ClientKey,
            ct);

        var username = Account.NormalizeUsername(request.Identifier);
        await attemptGuard.EnsureLoginAllowedAsync(username, ct);

        // One message for every failure so callers cannot probe which accounts exist
        var account = await accountReadService.FindByLoginAsync(username, ct);
        if (account is null)
        {
            await attemptGuard.RegisterLoginFailureAsync(username, ct);

            throw new UnauthorizedException(
                MessageCodes.InvalidCredentials,
                "Invalid username or password.");
        }

        var link = settings.AppId is null
            ? null
            : await accountAppReadService.FindAsync(
                account.Id,
                settings.AppId.Value,
                ct);
        var passwordHash = link?.PasswordHash ?? account.PasswordHash;
        var isPasswordValid = passwordService.Verify(
            passwordHash,
            request.Password);
        if (!isPasswordValid)
        {
            await attemptGuard.RegisterLoginFailureAsync(username, ct);
            await sessionWriteService.RecordFailedLoginAsync(
                account.Id,
                request.IpAddress,
                request.UserAgent,
                LoginResult.InvalidCredentials,
                settings.AppId,
                settings.ClientId,
                ct);

            throw new UnauthorizedException(
                MessageCodes.InvalidCredentials,
                "Invalid username or password.");
        }

        await attemptGuard.ResetLoginAsync(username, ct);

        if (!account.EmailConfirmed)
            throw new ForbiddenException("Email is not verified. Enter the code sent to your email before signing in.");

        if (account.Status == AccountStatus.PendingApproval)
            throw new ForbiddenException("Your account is waiting for administrator approval.");

        if (!account.CanSignIn())
            throw new ForbiddenException("Account cannot sign in.");

        if (settings.AppId is not null)
            EnsureLinkAllowsSignIn(link);

        var effective = await accountReadService.GetEffectivePermissionsAsync(
            account.Id,
            settings.AppId,
            ct);
        var permissions = await tenantScope.LimitAsync(effective, ct);
        var versions = await tokenVersions.ForAccountAsync(account, ct);
        var accessToken = accessTokenIssuer.Issue(account, permissions, versions);
        var refreshToken = refreshTokenFactory.Create();
        var refreshExpiresAt = DateTime.UtcNow.Add(
            _settings.RefreshTokenLifetime);

        await sessionWriteService.OpenAsync(
            account.Id,
            request.IpAddress,
            request.UserAgent,
            accessToken.JwtId,
            refreshToken.Hash,
            refreshExpiresAt,
            settings.AppId,
            settings.ClientId,
            ct);

        return new AuthTokensResult(
            accessToken.Value,
            accessToken.ExpiresAt,
            refreshToken.Value,
            refreshExpiresAt);
    }

    private static void EnsureLinkAllowsSignIn(AccountApp? link)
    {
        if (link is null)
            throw new ForbiddenException("This account is not registered for this app. Register or link it first.");

        if (link.Status == AccountAppStatus.PendingVerification)
            throw new ForbiddenException("The link to this app is not verified. Enter the code sent to your email.");

        if (!link.CanSignIn())
            throw new ForbiddenException("Access to this app is disabled for your account.");
    }
}
