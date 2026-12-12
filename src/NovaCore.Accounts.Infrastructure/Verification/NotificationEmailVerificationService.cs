using System.Security.Cryptography;

using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.Accounts.Infrastructure.Verification.Contracts;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;

namespace NovaCore.Accounts.Infrastructure.Verification;

/// <summary>
/// Hands random codes to the notification service as an event.
/// </summary>
public sealed class NotificationEmailVerificationService(
    IEventOutbox outbox,
    IOptions<AuthSettings> settings) : IEmailVerificationService
{
    private const int _codeLimit = 1_000_000;

    public string NewCode()
        => RandomNumberGenerator.GetInt32(_codeLimit).ToString("D6");

    public string HashCode(string code) => VerificationCodeHash.Of(code);

    public async Task SendAsync(
        string email,
        string code,
        CancellationToken ct = default)
    {
        var lifetime = (int)Math.Ceiling(settings.Value.EmailVerificationLifetime.TotalMinutes);
        var integrationEvent = new EmailVerificationCodeRequestedIntegrationEvent(
            email,
            code,
            lifetime);

        await outbox.PublishAsync(integrationEvent, ct);
    }
}
