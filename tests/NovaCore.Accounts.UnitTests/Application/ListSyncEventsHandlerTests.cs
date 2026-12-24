using NovaCore.Accounts.Application.Abstractions.Tenancy;
using NovaCore.Accounts.Application.Features.Tenancy.Queries.ListSyncEvents;

namespace NovaCore.Accounts.UnitTests.Application;

public sealed class ListSyncEventsHandlerTests
{
    private readonly Guid _tenantId = Guid.CreateVersion7();
    private readonly ITenantInitHistory _history = Substitute.For<ITenantInitHistory>();
    private readonly ListSyncEventsHandler _handler;

    public ListSyncEventsHandlerTests()
    {
        _handler = new ListSyncEventsHandler(_history);
    }

    [Fact]
    public async Task NeverRun_ReturnsTheEventWithNoStatus()
    {
        _history.GetAsync(_tenantId, Arg.Any<CancellationToken>()).Returns((TenantInitRunInfo?)null);

        var result = await _handler.Handle(new ListSyncEventsQuery(_tenantId));

        var item = result.ShouldHaveSingleItem();
        item.Code.ShouldBe("tenant-initialize");
        item.LastStatus.ShouldBeNull();
        item.Runs.ShouldBe(0);
    }

    [Fact]
    public async Task AfterARun_ReturnsItsStatus()
    {
        var at = DateTime.UtcNow;
        _history
            .GetAsync(_tenantId, Arg.Any<CancellationToken>())
            .Returns(new TenantInitRunInfo("Failed", at, null, "boom", 2));

        var result = await _handler.Handle(new ListSyncEventsQuery(_tenantId));

        var item = result.ShouldHaveSingleItem();
        item.LastStatus.ShouldBe("Failed");
        item.LastError.ShouldBe("boom");
        item.Runs.ShouldBe(2);
    }
}
