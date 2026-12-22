using System.Text.Json;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Permissions;
using NovaCore.Accounts.Application.Abstractions.Tenancy;
using NovaCore.Accounts.Application.Features.Auth.Permissions.DTOs;
using NovaCore.Accounts.Infrastructure.Messaging;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.Contract.Tenants.Events;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class TenantInitializeRequestedConsumerTests
{
    private readonly Guid _tenantId = Guid.CreateVersion7();
    private readonly ITenantRunner _runner = Substitute.For<ITenantRunner>();
    private readonly IPermissionReadService _read = Substitute.For<IPermissionReadService>();
    private readonly IPermissionCatalogWriteService _write = Substitute.For<IPermissionCatalogWriteService>();
    private readonly ITenantDatabaseInitializer _initializer = Substitute.For<ITenantDatabaseInitializer>();
    private readonly ITenantInitHistory _history = Substitute.For<ITenantInitHistory>();
    private readonly TenantInitializeRequestedConsumer _consumer;
    private readonly PermissionCatalogChange _catalog = new([new("tenant-service:tenants:view", "tenant", ["Role"])], []);

    public TenantInitializeRequestedConsumerTests()
    {
        var provider = Substitute.For<IServiceProvider>();
        provider.GetService(typeof(IPermissionReadService)).Returns(_read);
        provider.GetService(typeof(IPermissionCatalogWriteService)).Returns(_write);
        provider.GetService(typeof(ITenantDatabaseInitializer)).Returns(_initializer);
        provider.GetService(typeof(ITenantInitHistory)).Returns(_history);
        _runner
            .RunAsync(
                Arg.Any<Guid?>(),
                Arg.Any<Func<IServiceProvider, CancellationToken, Task>>(),
                Arg.Any<CancellationToken>())
            .Returns(call => call.ArgAt<Func<IServiceProvider, CancellationToken, Task>>(1)(provider, CancellationToken.None));
        _read.GetCatalogAsync(Arg.Any<CancellationToken>()).Returns(_catalog);
        _consumer = new TenantInitializeRequestedConsumer(
            _runner,
            Options.Create(new TenantInitializeConsumerSettings()),
            NullLogger<TenantInitializeRequestedConsumer>.Instance);
    }

    private string Message() => JsonSerializer.Serialize(
        new TenantInitializeRequestedIntegrationEvent(_tenantId, "acme"));

    [Fact]
    public async Task Handle_MigratesCopiesTheCatalogAndRecordsSuccess()
    {
        await _consumer.HandleAsync(Message(), new Dictionary<string, string>());

        await _initializer.Received(1).MigrateAsync(Arg.Any<CancellationToken>());
        await _write.Received(1).ApplyAsync(_catalog, Arg.Any<CancellationToken>());
        await _history.Received(1).RecordAsync(_tenantId, true, null, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BrokenTenantDatabase_RecordsFailureWithoutThrowing()
    {
        _initializer.MigrateAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("connection refused")));

        await Should.NotThrowAsync(() => _consumer.HandleAsync(Message(), new Dictionary<string, string>()));

        await _write.DidNotReceiveWithAnyArgs().ApplyAsync(default!, default);
        await _history.Received(1).RecordAsync(_tenantId, false, "connection refused", Arg.Any<CancellationToken>());
    }
}
