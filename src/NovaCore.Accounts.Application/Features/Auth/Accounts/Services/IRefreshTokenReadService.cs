using NovaCore.Accounts.Domain.Auth.Accounts;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public interface IRefreshTokenReadService
{
    /// <summary>
    /// Finds a refresh token by its hash
    /// </summary>
    /// <param name="hash">Hash of the token value</param>
    /// <returns>The token, or null</returns>
    Task<RefreshToken?> FindByHashAsync(
        string hash,
        CancellationToken ct = default);
}
