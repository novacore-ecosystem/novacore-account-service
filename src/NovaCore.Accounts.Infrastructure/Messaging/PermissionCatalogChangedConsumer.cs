using System.Text.Json;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Messaging.Abstractions;

namespace NovaCore.Accounts.Infrastructure.Messaging;

/// <summary>
/// Applies permission catalog changes published by other services
/// </summary>
/// <remarks>
/// Safe to receive more than once: applying the same change again changes nothing.
/// </remarks>
public sealed class PermissionCatalogChangedConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<PermissionCatalogConsumerSettings> settings) : IIntegrationEventConsumer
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

        await using var scope = scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IPermissionCatalogWriteService>();
        await service.ApplyAsync(change, ct);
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
}
