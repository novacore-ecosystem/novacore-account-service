using System.Security.Cryptography;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Security;
using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Application.Abstractions.Verification;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Accounts.Infrastructure.Verification;

/// <summary>
/// Hands random codes to the notification service as an event
/// </summary>
public sealed class NotificationEmailVerificationService(
    IEventOutbox outbox,
    IHttpContextAccessor httpContextAccessor,
    IClientSettingsReader clientSettingsReader,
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
        var client = await FindClientAsync(ct);
        var lifetime = (int)Math.Ceiling(
            settings.Value.EmailVerificationLifetime.TotalMinutes);
        var integrationEvent = new EmailVerificationCodeRequestedIntegrationEvent(
            email,
            code,
            lifetime,
            TenantId: client.TenantId,
            AppId: client.AppId);

        await outbox.PublishAsync(integrationEvent, ct);
    }

    /// <summary>
    /// Finds the tenant and app the current request comes from
    /// </summary>
    /// <returns>Their settings, or the default ones when the request names no known client</returns>
    private async Task<ClientSettings> FindClientAsync(CancellationToken ct)
    {
        var clientKey = httpContextAccessor.HttpContext?.Request.Headers[HeaderKeyConstant.TenantClientKey].FirstOrDefault();
        try
        {
            return await clientSettingsReader.GetAsync(clientKey, ct);
        }
        catch (UnauthorizedException)
        {
            // Only existing accounts get a code, so rejecting here would reveal which ones exist
            return ClientSettings.Default;
        }
    }
}
