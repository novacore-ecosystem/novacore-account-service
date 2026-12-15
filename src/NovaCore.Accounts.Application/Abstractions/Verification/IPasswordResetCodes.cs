namespace NovaCore.Accounts.Application.Abstractions.Verification;

/// <summary>
/// Short-lived codes that authorize a password reset; nothing is stored in the database.
/// </summary>
public interface IPasswordResetCodes
{
    /// <summary>
    /// Keeps the hash of a code, replacing any earlier one.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="codeHash">Hash of the code</param>
    /// <param name="lifetime">How long the code stays valid</param>
    Task StoreAsync(
        Guid accountId,
        string codeHash,
        TimeSpan lifetime,
        CancellationToken ct = default);

    /// <summary>
    /// Checks a code and spends it when it matches.
    /// </summary>
    /// <param name="accountId">Account id</param>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <returns>True when the code matched</returns>
    Task<bool> TryConsumeAsync(
        Guid accountId,
        string codeHash,
        CancellationToken ct = default);
}
