using Microsoft.Extensions.DependencyInjection;

using NovaCore.Accounts.Application.Abstractions.Settings;
using NovaCore.Accounts.Infrastructure.Tenancy;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.MultiTenancy.Models;
using NovaCore.BuildingBlock.MultiTenancy.Settings;

namespace NovaCore.Accounts.UnitTests.Infrastructure;

public sealed class TenantPermissionScopeTests
{
    private readonly ICurrentTenant _tenant = Substitute.For<ICurrentTenant>();
    private readonly ITenantSettingReader _reader = Substitute.For<ITenantSettingReader>();
    private readonly ICurrentApp _app = Substitute.For<ICurrentApp>();
    private readonly Guid _appId = Guid.NewGuid();

    private string Enabled => $"Permissions:{_appId:D}:Boundary:Enabled";
    private string Keys => $"Permissions:{_appId:D}:Boundary:Keys";

    private TenantPermissionScope Create(Dictionary<string, string> settings)
    {
        _tenant.Configuration.Returns(new TenantConfiguration { Key = "acme" });
        _app.GetAppIdAsync(Arg.Any<CancellationToken>()).Returns(_appId);
        _reader
            .GetAsync("acme", Arg.Any<CancellationToken>())
            .Returns(settings);
        var provider = new ServiceCollection()
            .AddSingleton(_reader)
            .BuildServiceProvider();

        return new TenantPermissionScope(_tenant, _app, provider);
    }

    [Fact]
    public async Task Limit_BoundaryOff_KeepsEverything()
    {
        var scope = Create(new() { [Enabled] = "false" });

        var result = await scope.LimitAsync(["a:b:view", "c:d:view"]);

        result.ShouldBe(["a:b:view", "c:d:view"]);
    }

    [Fact]
    public async Task Limit_BoundaryOn_KeepsOnlyKeysInTheScope()
    {
        var scope = Create(new()
        {
            [Enabled] = "true",
            [Keys] = "[\"a:b:view\"]",
        });

        var result = await scope.LimitAsync(["a:b:view", "c:d:view", "system:root"]);

        result.ShouldBe(["a:b:view", "system:root"]);
    }

    [Fact]
    public async Task FindOutside_BoundaryOn_ReturnsKeysNotInTheScope()
    {
        var scope = Create(new()
        {
            [Enabled] = "true",
            [Keys] = "[\"a:b:view\"]",
        });

        var result = await scope.FindOutsideAsync(["a:b:view", "c:d:view"]);

        result.ShouldBe(["c:d:view"]);
    }

    [Fact]
    public async Task FindOutside_HostContext_ReturnsNothing()
    {
        _tenant.Configuration.Returns((TenantConfiguration?)null);
        var scope = new TenantPermissionScope(_tenant, _app, new ServiceCollection().BuildServiceProvider());

        var result = await scope.FindOutsideAsync(["c:d:view"]);

        result.ShouldBeEmpty();
    }

    [Fact]
    public async Task Limit_RequestWithoutApp_KeepsEverything()
    {
        var scope = Create(new()
        {
            [Enabled] = "true",
            [Keys] = "[]",
        });
        _app.GetAppIdAsync(Arg.Any<CancellationToken>()).Returns((Guid?)null);

        var result = await scope.LimitAsync(["a:b:view"]);

        result.ShouldBe(["a:b:view"]);
    }

    [Fact]
    public async Task Limit_BoundaryOfAnotherApp_DoesNotApply()
    {
        var scope = Create(new()
        {
            [$"Permissions:{Guid.NewGuid():D}:Boundary:Enabled"] = "true",
            [$"Permissions:{Guid.NewGuid():D}:Boundary:Keys"] = "[]",
        });

        var result = await scope.LimitAsync(["a:b:view"]);

        result.ShouldBe(["a:b:view"]);
    }
}
