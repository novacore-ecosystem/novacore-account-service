using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

public sealed record AuthTokensResult(
    [Sensitive(visibleTail: 4)] string AccessToken,
    DateTime AccessTokenExpiresAt,
    [Sensitive(visibleTail: 4)] string RefreshToken,
    DateTime RefreshTokenExpiresAt);
