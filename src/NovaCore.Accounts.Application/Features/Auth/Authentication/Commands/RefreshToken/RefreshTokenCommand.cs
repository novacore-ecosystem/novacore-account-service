using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(
    string RefreshToken) : ICommand<AuthTokensResult>;
