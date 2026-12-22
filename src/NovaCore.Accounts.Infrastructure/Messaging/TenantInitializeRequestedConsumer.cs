using System.Text.Json;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Tenancy;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.BuildingBlock.Messaging.Abstractions;

namespace NovaCore.Accounts.Infrastructure.Messaging;

/// <summary>
/// Prepares the database of a tenant: applies the schema and copies the permission catalog of the host
/// </summary>
/// <remarks>
/// Safe to receive more than once: migrations skip what is applied and the catalog is an upsert.
/// A failure is recorded in the history and logged, not retried, so a wrong connection never loops;
/// asking again from the console runs it again.
/// </remarks>
public sealed class TenantInitializeRequestedConsumer(
    ITenantRunner tenantRunner,
    IOptions<TenantInitializeConsumerSettings> settings,
    ILogger<TenantInitializeRequestedConsumer> logger) : IIntegrationEventConsumer
{
    public IEnumerable<string> Topics => settings.Value.Topics;

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var received = JsonSerializer.Deserialize<TenantInitializeRequestedIntegrationEvent>(message)
            ?? throw new InvalidOperationException("The message is not a tenant initialize request.");

        // History lives in the service's own database, so it is written as the host
        PermissionCatalogChange catalog = new([], []);
        await tenantRunner.RunAsync(
            tenantId: null,
            async (services, token) => catalog = await services
                .GetRequiredService<IPermissionReadService>()
                .GetCatalogAsync(token),
            ct);

        string? error = null;
        try
        {
            await tenantRunner.RunAsync(
                received.TenantId,
                async (services, token) =>
                {
                    await services
                        .GetRequiredService<ITenantDatabaseInitializer>()
                        .MigrateAsync(token);
                    await services
                        .GetRequiredService<IPermissionCatalogWriteService>()
                        .ApplyAsync(catalog, token);
                },
                ct);
        }
        catch (Exception exception) when (!ct.IsCancellationRequested)
        {
            error = exception.Message.Length <= 500
                ? exception.Message
                : exception.Message[..500];
            logger.LogWarning(
                exception,
                "Tenant {TenantId} initialization failed",
                received.TenantId);
        }

        await tenantRunner.RunAsync(
            tenantId: null,
            (services, token) => services
                .GetRequiredService<ITenantInitHistory>()
                .RecordAsync(received.TenantId, error is null, error, token),
            ct);
    }
}
