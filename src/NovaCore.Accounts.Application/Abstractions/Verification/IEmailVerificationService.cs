namespace NovaCore.Accounts.Application.Abstractions.Verification;

public interface IEmailVerificationService
{
    /// <summary>
    /// Creates a code to confirm an email.
    /// </summary>
    /// <returns>The code</returns>
    string NewCode();

    /// <summary>
    /// Hashes a code for storage and comparison.
    /// </summary>
    /// <param name="code">Code</param>
    /// <returns>The hash</returns>
    string HashCode(string code);

    /// <summary>
    /// Delivers a code to an address.
    /// </summary>
    /// <param name="email">Address</param>
    /// <param name="code">Code</param>
    Task SendAsync(
        string email,
        string code,
        CancellationToken ct = default);
}
