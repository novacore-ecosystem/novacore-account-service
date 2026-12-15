namespace NovaCore.Accounts.Application.Abstractions.Security;

/// <summary>
/// Limits wrong passwords, wrong codes and code sends; nothing is stored in the database.
/// </summary>
public interface IAuthAttemptGuard
{
    /// <summary>
    /// Fails while sign-in of a subject is paused.
    /// </summary>
    /// <param name="subject">Sign-in name or account id</param>
    Task EnsureLoginAllowedAsync(
        string subject,
        CancellationToken ct = default);

    /// <summary>
    /// Counts a wrong password.
    /// </summary>
    /// <param name="subject">Sign-in name or account id</param>
    Task RegisterLoginFailureAsync(
        string subject,
        CancellationToken ct = default);

    /// <summary>
    /// Forgets the wrong passwords of a subject.
    /// </summary>
    /// <param name="subject">Sign-in name or account id</param>
    Task ResetLoginAsync(
        string subject,
        CancellationToken ct = default);

    /// <summary>
    /// Fails while code entry for a subject is paused.
    /// </summary>
    /// <param name="purpose">What the code is for</param>
    /// <param name="subject">Sign-in name or account id</param>
    Task EnsureCodeAllowedAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default);

    /// <summary>
    /// Counts a wrong code.
    /// </summary>
    /// <param name="purpose">What the code is for</param>
    /// <param name="subject">Sign-in name or account id</param>
    Task RegisterCodeFailureAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default);

    /// <summary>
    /// Forgets the wrong codes of a subject.
    /// </summary>
    /// <param name="purpose">What the code is for</param>
    /// <param name="subject">Sign-in name or account id</param>
    Task ResetCodeAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default);

    /// <summary>
    /// Fails when a code was sent to the subject too recently, otherwise starts the wait.
    /// </summary>
    /// <param name="purpose">What the code is for</param>
    /// <param name="subject">Sign-in name or account id</param>
    Task StartResendAsync(
        AuthCodePurpose purpose,
        string subject,
        CancellationToken ct = default);
}
