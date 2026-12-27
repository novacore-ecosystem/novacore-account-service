using NovaCore.Accounts.Infrastructure.Caching;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class TenantCacheKeyTests
{
    [Fact]
    public void ForTenant_TwoTenants_GivesDifferentKeys()
    {
        var first = AccountCacheKeys.ForTenant("key", Guid.NewGuid());
        var second = AccountCacheKeys.ForTenant("key", Guid.NewGuid());

        first.ShouldNotBe(second);
    }

    [Fact]
    public void ForTenant_NoTenant_MarksTheHost()
        => AccountCacheKeys.ForTenant("key", null).ShouldBe("key:tenant:host");
}
