namespace NovaCore.Accounts.Application.Abstractions.Verification;

/// <summary>
/// Creates invitation tokens and delivers the link that carries one
/// </summary>
public interface IInvitationSender
{
    /// <summary>
    /// Creates a token that cannot be guessed
    /// </summary>
    /// <returns>The token</returns>
    string NewToken();

    /// <summary>
    /// Delivers the invitation link to an address
    /// </summary>
    /// <param name="message">Invitation to deliver</param>
    Task SendAsync(
        InvitationMessage message,
        CancellationToken ct = default);
}

public sealed record InvitationMessage(
    Guid AccountId,
    string Email,
    string Token,
    Guid? AppId,
    bool HasAccount);
