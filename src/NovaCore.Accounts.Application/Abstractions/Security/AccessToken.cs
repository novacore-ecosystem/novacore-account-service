namespace NovaCore.Accounts.Application.Abstractions.Security;

public sealed record AccessToken(
    string Value,
    Guid JwtId,
    DateTime ExpiresAt);
