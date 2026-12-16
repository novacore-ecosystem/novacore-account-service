using NovaCore.Accounts.Infrastructure.Messaging;
using NovaCore.BuildingBlock.Contract.Accounts.Events;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class PermissionCatalogChangedConsumerTests
{
    [Fact]
    public void ToChange_SplitsUpsertsAndRemovals()
    {
        var received = new PermissionCatalogChangedIntegrationEvent(
            "tenant-service",
            [],
            [
                new PermissionChange(
                    "tenant:view",
                    "tenant",
                    ["Role"],
                    CatalogOperation.Upsert,
                    []),
                new PermissionChange(
                    "tenant:old",
                    null,
                    [],
                    CatalogOperation.Remove,
                    []),
            ]);

        var change = PermissionCatalogChangedConsumer.ToChange(received);

        change.Present.ShouldHaveSingleItem().Key.ShouldBe("tenant:view");
        change.Removed.ShouldBe(["tenant:old"]);
    }

    [Fact]
    public void ToChange_SkipsUpsertWithoutGroup()
    {
        var received = new PermissionCatalogChangedIntegrationEvent(
            "tenant-service",
            [],
            [new PermissionChange(
                "tenant:view",
                null,
                ["Role"],
                CatalogOperation.Upsert,
                [])]);

        PermissionCatalogChangedConsumer.ToChange(received)
            .Present
            .ShouldBeEmpty();
    }
}
