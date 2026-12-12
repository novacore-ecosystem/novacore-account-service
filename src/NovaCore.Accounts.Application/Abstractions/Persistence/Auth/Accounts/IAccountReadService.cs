using NovaCore.Accounts.Domain.Auth.Accounts;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountReadService
{
    /// <summary>
    /// Finds an account by sign-in name or email.
    /// </summary>
    /// <param name="identifier">Normalized name or email</param>
    /// <returns>The account, or null</returns>
    Task<Account?> FindByLoginAsync(
        string identifier,
        CancellationToken ct = default);

    /// <summary>
    /// Finds an account by id.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <returns>The account, or null</returns>
    Task<Account?> FindByIdAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Whether a sign-in name or email is taken.
    /// </summary>
    /// <param name="username">Normalized sign-in name</param>
    /// <param name="email">Email</param>
    /// <returns>True when taken</returns>
    Task<bool> ExistsAsync(
        string username,
        string email,
        CancellationToken ct = default);

    /// <summary>
    /// Resolves the permissions an account holds through its roles and positions.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <returns>Distinct permission keys</returns>
    Task<string[]> GetEffectivePermissionsAsync(
        Guid accountId,
        CancellationToken ct = default);
}
