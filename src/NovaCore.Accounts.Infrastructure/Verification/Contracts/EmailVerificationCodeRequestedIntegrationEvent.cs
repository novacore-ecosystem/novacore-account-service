using NovaCore.BuildingBlock.Messaging.Abstractions;

namespace NovaCore.Accounts.Infrastructure.Verification.Contracts;

// TEMP-BB: BuildingBlock.Contract
public sealed record EmailVerificationCodeRequestedIntegrationEvent(
    string Email,
    string Code,
    int ExpiresInMinutes,
    string? CorrelationId = null) : IIntegrationEvent
{
    /// <summary>Id that groups the event with the request that raised it.</summary>
    public string CorrelationId { get; } = CorrelationId ?? Guid.NewGuid().ToString();
    /// <summary>Name of the event.</summary>
    public string EventType { get; init; } = nameof(EmailVerificationCodeRequestedIntegrationEvent);
    /// <summary>Publication moment.</summary>
    public DateTime PublishedAt { get; init; } = DateTime.UtcNow;
}
