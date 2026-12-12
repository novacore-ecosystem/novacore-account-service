namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

public sealed record AuthTokensResult(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
