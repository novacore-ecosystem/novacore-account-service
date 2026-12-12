namespace NovaCore.Accounts.Application.Abstractions.Security;

public interface IRefreshTokenFactory
{
    /// <summary>
    /// Creates a random refresh token.
    /// </summary>
    /// <returns>The value to hand out and the hash to store</returns>
    RefreshTokenValue Create();

    /// <summary>
    /// Hashes a presented refresh token for lookup.
    /// </summary>
    /// <param name="value">Token value</param>
    /// <returns>The hash</returns>
    string Hash(string value);
}
