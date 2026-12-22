using System.Text.Json;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Messaging.Abstractions;

namespace NovaCore.Accounts.Infrastructure.Messaging;

/// <summary>
/// Applies permission catalog changes published by other services to the host and every tenant
/// </summary>
/// <remarks>
/// Safe to receive more than once: applying the same change again changes nothing.
/// A tenant that cannot be reached is skipped and logged so one broken database never blocks the rest;
/// a failure on the host is rethrown so the message is retried.
/// </remarks>
public sealed class PermissionCatalogChangedConsumer(
    ITenantRunner tenantRunner,
    IOptions<PermissionCatalogConsumerSettings> settings,
    ILogger<PermissionCatalogChangedConsumer> logger) : IIntegrationEventConsumer
{
    public IEnumerable<string> Topics => settings.Value.Topics;

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var received = JsonSerializer.Deserialize<PermissionCatalogChangedIntegrationEvent>(message);
        if (received is null) return;

        var change = ToChange(received);
        var tenantIds = await tenantRunner.ListAsync(ct);

        foreach (var tenantId in tenantIds)
            await ApplyToAsync(tenantId, change, ct);
    }

    /// <summary>
    /// Converts a received event to a catalog change
    /// </summary>
    /// <param name="received">Received event</param>
    /// <returns>The catalog change</returns>
    public static PermissionCatalogChange ToChange(
        PermissionCatalogChangedIntegrationEvent received)
    {
        var present = received.Permissions
            .Where(x => x.Operation == CatalogOperation.Upsert && !string.IsNullOrWhiteSpace(x.GroupCode))
            .Select(x => new PermissionCatalogEntry(
                x.Key,
                x.GroupCode!,
                [.. x.AllowedProviders]));
        var removed = received.Permissions
            .Where(x => x.Operation == CatalogOperation.Remove)
            .Select(x => x.Key);

        return new PermissionCatalogChange([.. present], [.. removed]);
    }

    /// <summary>
    /// Applies the change to one database
    /// </summary>
    /// <param name="tenantId">Tenant, or null for the host</param>
    /// <param name="change">Catalog change</param>
    private async Task ApplyToAsync(
        Guid? tenantId,
        PermissionCatalogChange change,
        CancellationToken ct)
    {
        try
        {
            await tenantRunner.RunAsync(
                tenantId,
                (services, token) => services
                    .GetRequiredService<IPermissionCatalogWriteService>()
                    .ApplyAsync(change, token),
                ct);
        }
        catch (Exception exception) when (tenantId is not null && !ct.IsCancellationRequested)
        {
            logger.LogWarning(
                exception,
                "Permission catalog change skipped for tenant {TenantId}",
                tenantId);
        }
    }
}
