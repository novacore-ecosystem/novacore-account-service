using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;
using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;
using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.Accounts.Domain.Auth.Enums;
using NovaCore.BuildingBlock.Application.Abstractions.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;

public sealed class LoginHandler(
    IAccountReadService accountReadService,
    ISessionWriteService sessionWriteService,
    IPasswordService passwordService,
    IAccessTokenIssuer accessTokenIssuer,
    IRefreshTokenFactory refreshTokenFactory,
    IOptions<AuthSettings> options) : ICommandHandler<LoginCommand, AuthTokensResult>
{
    private readonly AuthSettings _settings = options.Value;

    public async Task<AuthTokensResult> Handle(
        LoginCommand request,
        CancellationToken ct = default)
    {
        var account = await accountReadService.FindByLoginAsync(Account.NormalizeUsername(request.Identifier), ct);

        // One message for every failure so callers cannot probe which accounts exist
        if (account is null) throw new UnauthorizedException("Invalid username or password.");

        if (!passwordService.Verify(account.PasswordHash, request.Password))
        {
            await sessionWriteService.RecordFailedLoginAsync(
                account.Id,
                request.IpAddress,
                request.UserAgent,
                LoginResult.InvalidCredentials,
                _settings.MaxFailedLoginAttempts,
                ct);

            throw new UnauthorizedException("Invalid username or password.");
        }

        if (!account.EmailConfirmed)
            throw new ForbiddenException("Email is not verified. Enter the code sent to your email before signing in.");

        if (account.Status == AccountStatus.PendingApproval)
            throw new ForbiddenException("Your account is waiting for administrator approval.");

        if (!account.CanSignIn())
            throw new ForbiddenException("Account cannot sign in.");

        var permissions = await accountReadService.GetEffectivePermissionsAsync(account.Id, ct);
        var accessToken = accessTokenIssuer.Issue(account, permissions);
        var refreshToken = refreshTokenFactory.Create();
        var refreshExpiresAt = DateTime.UtcNow.Add(_settings.RefreshTokenLifetime);

        await sessionWriteService.OpenAsync(
            account.Id,
            request.IpAddress,
            request.UserAgent,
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
