using System.Text.Json;

using MediatR;

using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Features.Auth.Roles.Commands.SeedAppRoles;
using NovaCore.Accounts.Infrastructure.Messaging;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Contract.Tenants.Events;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class TenantAppLinkedConsumerTests
{
    private readonly Guid _tenantId = Guid.CreateVersion7();
    private readonly Guid _appId = Guid.CreateVersion7();
    private readonly ITenantRunner _runner = Substitute.For<ITenantRunner>();
    private readonly ISender _sender = Substitute.For<ISender>();

    [Fact]
    public async Task Handle_SeedsTheRolesOfTheAppInsideTheTenant()
    {
        var provider = Substitute.For<IServiceProvider>();
        provider.GetService(typeof(ISender)).Returns(_sender);
        _runner
            .RunAsync(
                Arg.Any<Guid?>(),
                Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(),
                Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<Func<IServiceProvider, CancellationToken, Task>>(1)(provider, CancellationToken.None));
        var consumer = new TenantAppLinkedConsumer(
            _runner,
            Options.Create(new TenantAppLinkedConsumerSettings()));
        var message = JsonSerializer.Serialize(
            new TenantAppLinkedIntegrationEvent(_tenantId, _appId, "chat"));

        await consumer.HandleAsync(message, new Dictionary<string, string>());

        await _runner.Received(1).RunAsync(
            _tenantId,
            Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(),
            Arg.Any<CancellationToken>());
        await _sender.Received(1).Send(
            Arg.Is<SeedAppRolesCommand>(x => x!.AppId == _appId),
            Arg.Any<CancellationToken>());
    }
}
