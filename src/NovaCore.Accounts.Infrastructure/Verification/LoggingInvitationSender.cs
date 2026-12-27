using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Abstractions.Verification;

namespace NovaCore.Accounts.Infrastructure.Verification;

/// <summary>
/// Stand-in while notifications are switched off: nothing is delivered
/// </summary>
/// <remarks>
/// The link carries a secret, so it is not logged.
/// </remarks>
public sealed class LoggingInvitationSender(
    ILogger<LoggingInvitationSender> logger) : IInvitationSender
{
    public string NewToken() => InvitationToken.New();

    public Task SendAsync(
        InvitationMessage message,
        CancellationToken ct = default)
    {
        logger.LogInformation("Notifications are off; no invitation was sent to {Email}",
            message.Email);

        return Task.CompletedTask;
    }
}
