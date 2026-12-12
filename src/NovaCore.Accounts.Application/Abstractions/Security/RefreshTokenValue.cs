namespace NovaCore.Accounts.Application.Abstractions.Security;

public sealed record RefreshTokenValue(
    string Value,
    string Hash);
