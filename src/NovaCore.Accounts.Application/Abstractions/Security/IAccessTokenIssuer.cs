using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Security;

public interface IAccessTokenIssuer
{
    /// <summary>
    /// Issues an access token that carries the effective permissions
    /// </summary>
    /// <param name="account">Account</param>
    /// <param name="permissions">Effective permission keys</param>
    /// <param name="versions">Versions the token carries</param>
    /// <returns>Token, its id and expiry</returns>
    AccessToken Issue(
        Account account,
        IReadOnlyCollection<string> permissions,
        TokenVersions versions);
}
