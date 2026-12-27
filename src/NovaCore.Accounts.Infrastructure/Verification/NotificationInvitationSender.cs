using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;

namespace NovaCore.Accounts.Infrastructure.Verification;

/// <summary>
/// Hands invitation links to the notification service as an event
/// </summary>
/// <remarks>
/// The link names the tenant, so the page that accepts it needs no tenant choice.
/// </remarks>
public sealed class NotificationInvitationSender(
    IEventOutbox outbox,
    ICurrentTenant currentTenant,
    IOptions<InvitationSettings> settings) : IInvitationSender
{
    public string NewToken() => InvitationToken.New();

    public async Task SendAsync(
        InvitationMessage message,
        CancellationToken ct = default)
    {
        var link = BuildLink(message);
        var integrationEvent = new EmailVerificationRequestedIntegrationEvent(
            message.AccountId.ToString(),
            message.Email,
            link,
            TenantId: currentTenant.Id,
            AppId: message.AppId);

        await outbox.PublishAsync(integrationEvent, ct);
    }

    /// <summary>
    /// Builds the address the invited person opens
    /// </summary>
    /// <param name="message">Invitation</param>
    /// <returns>The link</returns>
    private string BuildLink(InvitationMessage message)
    {
        var query = new Dictionary<string, string?>
        {
            ["tenant"] = currentTenant.Configuration?.Key,
            ["email"] = message.Email,
            ["code"] = message.Token,
            ["existing"] = message.HasAccount ? "1" : null,
        };
        var parts = query
            .Where(x => x.Value is not null)
            .Select(x => $"{x.Key}={Uri.EscapeDataString(x.Value!)}");

        return $"{settings.Value.AcceptUrl}?{string.Join('&', parts)}";
    }
}
