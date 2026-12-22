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
                    "tenant-service:tenants:view",
                    "tenant",
                    ["Role"],
                    CatalogOperation.Upsert,
                    []),
                new PermissionChange(
                    "tenant-service:tenants:old",
                    null,
                    [],
                    CatalogOperation.Remove,
                    []),
            ]);

        var change = PermissionCatalogChangedConsumer.ToChange(received);

        change.Present.ShouldHaveSingleItem().Key.ShouldBe("tenant-service:tenants:view");
        change.Removed.ShouldBe(["tenant-service:tenants:old"]);
    }

    [Fact]
    public void ToChange_SkipsUpsertWithoutGroup()
    {
        var received = new PermissionCatalogChangedIntegrationEvent(
            "tenant-service",
            [],
            [new PermissionChange(
                "tenant-service:tenants:view",
                null,
                ["Role"],
                CatalogOperation.Upsert,
                [])]);

        PermissionCatalogChangedConsumer.ToChange(received)
            .Present
            .ShouldBeEmpty();
    }
}
