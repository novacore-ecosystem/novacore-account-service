using NovaCore.Accounts.Application.Features.Auth.Authentication.Common;

namespace NovaCore.Accounts.Application.Features.Auth.Authentication.Commands.Login;

public sealed record LoginCommand(
    string Identifier,
    string Password,
    string IpAddress,
    string? UserAgent,
    string? ClientKey = null) : ICommand<AuthTokensResult>;
