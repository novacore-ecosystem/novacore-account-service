using NovaCore.Accounts.Domain.Auth.Accounts;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

namespace NovaCore.Accounts.Application.Features.Auth.Accounts.Services;

public interface IAccountAppWriteService
{
    /// <summary>
    /// Stages a new link; the caller commits
    /// </summary>
    /// <param name="link">Link to add</param>
    Task AddAsync(
        AccountApp link,
        CancellationToken ct = default);

    /// <summary>
    /// Checks a code and activates the link when it matches
    /// </summary>
    /// <param name="id">Link id</param>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <returns>True when the link became active</returns>
    Task<bool> ConfirmAsync(
        Guid id,
        string codeHash,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the pending code
    /// </summary>
    /// <param name="id">Link id</param>
    /// <param name="codeHash">Hash of the new code</param>
    /// <param name="expiresAt">End of validity of the code</param>
    Task ResendCodeAsync(
        Guid id,
        string codeHash,
        DateTime expiresAt,
        CancellationToken ct = default);

    /// <summary>
    /// Sets the password used for the app
    /// </summary>
    /// <param name="id">Link id</param>
    /// <param name="passwordHash">Hashed password</param>
    Task SetPasswordAsync(
        Guid id,
        string passwordHash,
        CancellationToken ct = default);

    /// <summary>
    /// Goes back to the password of the account
    /// </summary>
    /// <param name="id">Link id</param>
    Task ClearPasswordAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Activates an invited link when the token matches
    /// </summary>
    /// <param name="id">Link id</param>
    /// <param name="codeHash">Hash of the invitation token</param>
    /// <param name="passwordHash">Password for the app; null keeps the current one</param>
    /// <returns>True when the link became active</returns>
    Task<bool> AcceptInvitationAsync(
        Guid id,
        string codeHash,
        string? passwordHash,
        CancellationToken ct = default);
}
