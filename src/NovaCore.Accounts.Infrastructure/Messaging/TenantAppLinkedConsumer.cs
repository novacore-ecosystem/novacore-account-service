using System.Text.Json;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.BuildingBlock.Messaging.Abstractions;

namespace NovaCore.Accounts.Infrastructure.Messaging;

/// <summary>
/// Gives an app the static roles it starts with when a tenant is granted the app
/// </summary>
/// <remarks>
/// Safe to receive more than once: roles that exist are left alone.
/// </remarks>
public sealed class TenantAppLinkedConsumer(
    ITenantRunner tenantRunner,
    IOptions<TenantAppLinkedConsumerSettings> settings) : IIntegrationEventConsumer
{
    public IEnumerable<string> Topics => settings.Value.Topics;

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var received = JsonSerializer.Deserialize<TenantAppLinkedIntegrationEvent>(message)
            ?? throw new InvalidOperationException("The message is not a tenant app grant.");

        var command = new SeedAppRolesCommand(received.AppId);
        await tenantRunner.RunAsync(
            received.TenantId,
            (services, token) => services
                .GetRequiredService<ISender>()
                .Send(command, token),
            ct);
    }
}
