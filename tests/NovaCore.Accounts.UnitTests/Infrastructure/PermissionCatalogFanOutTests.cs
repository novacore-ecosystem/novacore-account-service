using System.Text.Json;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using NovaCore.Accounts.Infrastructure.Messaging;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Contract.Accounts.Events;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class PermissionCatalogFanOutTests
{
    private static readonly Guid _tenantA = Guid.CreateVersion7();
    private static readonly Guid _tenantB = Guid.CreateVersion7();

    private readonly ITenantRunner _runner = Substitute.For<ITenantRunner>();
    private readonly PermissionCatalogChangedConsumer _consumer;
    private readonly string _message = JsonSerializer.Serialize(
        new PermissionCatalogChangedIntegrationEvent("svc", [], []));

    public PermissionCatalogFanOutTests()
    {
        _runner
            .ListAsync(Arg.Any<CancellationToken>())
            .Returns([null, _tenantA, _tenantB]);
        _consumer = new PermissionCatalogChangedConsumer(
            _runner,
            Options.Create(new PermissionCatalogConsumerSettings()),
            NullLogger<PermissionCatalogChangedConsumer>.Instance);
    }

    private static Task Handle(PermissionCatalogChangedConsumer consumer, string message)
        => consumer.HandleAsync(message, new Dictionary<string, string>());

    [Fact]
    public async Task Handle_RunsForTheHostAndEveryTenant()
    {
        await Handle(_consumer, _message);

        await _runner.Received(1).RunAsync(null, Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(), Arg.Any<CancellationToken>());
        await _runner.Received(1).RunAsync(_tenantA, Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(), Arg.Any<CancellationToken>());
        await _runner.Received(1).RunAsync(_tenantB, Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BrokenTenant_DoesNotStopTheOthers()
    {
        _runner
            .RunAsync(_tenantA, Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("db down")));

        await Should.NotThrowAsync(() => Handle(_consumer, _message));

        await _runner.Received(1).RunAsync(_tenantB, Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BrokenHost_Throws()
    {
        _runner
            .RunAsync(null, Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("db down")));

        await Should.ThrowAsync<InvalidOperationException>(() => Handle(_consumer, _message));
    }
}
